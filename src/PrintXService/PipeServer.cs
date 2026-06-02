using System;
using System.IO;
using System.IO.Pipes;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading;
using PrintXCore;

namespace PrintXService
{
    internal sealed class PipeServer
    {
        private const string PipeName = "PrintXServicePipe";

        private readonly Database _database;
        private readonly CancellationToken _cancellationToken;
        private Thread _serverThread;
        private volatile bool _stopping;

        public PipeServer(Database database, CancellationToken cancellationToken)
        {
            _database = database;
            _cancellationToken = cancellationToken;
        }

        public void Start()
        {
            _stopping = false;
            _serverThread = new Thread(ServerLoop);
            _serverThread.IsBackground = true;
            _serverThread.Name = "PrintXPipeServer";
            _serverThread.Start();
            ServiceLogger.Log("Pipe server started on pipe: " + PipeName);
        }

        public void Stop()
        {
            ServiceLogger.Log("Pipe server stop requested.");
            _stopping = true;

            // Create a dummy connection to unblock WaitForConnection if it's blocking
            try
            {
                using (var dummy = new NamedPipeClientStream(".", PipeName, PipeDirection.InOut))
                {
                    dummy.Connect(1000);
                }
            }
            catch
            {
                // Ignore - the server may already be shutting down
            }

            if (_serverThread != null && _serverThread.IsAlive)
            {
                if (!_serverThread.Join(TimeSpan.FromSeconds(5)))
                {
                    ServiceLogger.Log("Pipe server thread did not stop within the expected timeout.");
                }
            }

            ServiceLogger.Log("Pipe server stopped.");
        }

        private void ServerLoop()
        {
            while (!_cancellationToken.IsCancellationRequested && !_stopping)
            {
                NamedPipeServerStream pipeServer = null;
                try
                {
                    pipeServer = CreatePipeWithSecurity();
                    if (pipeServer == null)
                    {
                        // Fallback: create pipe without explicit security
                        pipeServer = new NamedPipeServerStream(
                            PipeName,
                            PipeDirection.InOut,
                            1,
                            PipeTransmissionMode.Byte,
                            PipeOptions.None);
                    }

                    pipeServer.WaitForConnection();

                    if (_cancellationToken.IsCancellationRequested || _stopping)
                    {
                        pipeServer.Dispose();
                        break;
                    }

                    HandleConnection(pipeServer);
                    pipeServer.Disconnect();
                    pipeServer.Dispose();
                    pipeServer = null;
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (IOException ex)
                {
                    if (_cancellationToken.IsCancellationRequested || _stopping)
                    {
                        break;
                    }

                    ServiceLogger.Log("Pipe server IO error.", ex);
                    Thread.Sleep(200);
                }
                catch (Exception ex)
                {
                    if (_cancellationToken.IsCancellationRequested || _stopping)
                    {
                        break;
                    }

                    ServiceLogger.Log("Pipe server loop error.", ex);
                    Thread.Sleep(200);
                }
                finally
                {
                    if (pipeServer != null)
                    {
                        try { pipeServer.Dispose(); }
                        catch { }
                    }
                }
            }

            ServiceLogger.Log("Pipe server loop exited.");
        }

        /// <summary>
        /// Tries to create a NamedPipeServerStream with explicit PipeSecurity
        /// granting ReadWrite to built-in Users so PrintXAdmin (running as
        /// a normal user) can connect when the service runs under SYSTEM.
        /// Returns null if setting ACLs fails (e.g. console-mode / dev).
        /// </summary>
        private NamedPipeServerStream CreatePipeWithSecurity()
        {
            try
            {
                var pipeSecurity = new PipeSecurity();
                pipeSecurity.AddAccessRule(new PipeAccessRule(
                    new SecurityIdentifier(WellKnownSidType.WorldSid, null),
                    PipeAccessRights.ReadWrite,
                    AccessControlType.Allow));

                return new NamedPipeServerStream(
                    PipeName,
                    PipeDirection.InOut,
                    1,
                    PipeTransmissionMode.Byte,
                    PipeOptions.None,
                    4096,
                    4096,
                    pipeSecurity);
            }
            catch (UnauthorizedAccessException)
            {
                ServiceLogger.Log("Could not set pipe security ACL; will use default security.");
                return null;
            }
            catch (Exception ex)
            {
                ServiceLogger.Log("PipeSecurity setup failed; will use default security.", ex);
                return null;
            }
        }

        private void HandleConnection(NamedPipeServerStream pipeServer)
        {
            PipeResponse response;
            string line = null;

            try
            {
                // Read one line from the pipe
                var sb = new StringBuilder();
                int byteVal;
                while ((byteVal = pipeServer.ReadByte()) != -1)
                {
                    var c = (char)byteVal;
                    if (c == '\n')
                    {
                        break;
                    }

                    if (c != '\r')
                    {
                        sb.Append(c);
                    }
                }

                line = sb.ToString();

                if (string.IsNullOrWhiteSpace(line))
                {
                    response = new PipeResponse { Success = false, Message = "Empty command received." };
                    WriteResponse(pipeServer, response);
                    return;
                }

                var command = IPCSerializer.Deserialize<PipeCommand>(line);
                if (command == null || string.IsNullOrWhiteSpace(command.CommandType))
                {
                    response = new PipeResponse { Success = false, Message = "Invalid command format." };
                    WriteResponse(pipeServer, response);
                    return;
                }

                ServiceLogger.Log("Pipe command received: " + command.CommandType);
                response = DispatchCommand(command);
                WriteResponse(pipeServer, response);
            }
            catch (Exception ex)
            {
                ServiceLogger.Log("Error handling pipe connection.", ex);

                try
                {
                    if (pipeServer.IsConnected)
                    {
                        response = new PipeResponse { Success = false, Message = ex.Message };
                        WriteResponse(pipeServer, response);
                    }
                }
                catch
                {
                    // Cannot send error response
                }
            }
        }

        private static void WriteResponse(NamedPipeServerStream pipeServer, PipeResponse response)
        {
            var json = IPCSerializer.Serialize(response);
            var bytes = Encoding.UTF8.GetBytes(json + "\n");
            pipeServer.Write(bytes, 0, bytes.Length);
            pipeServer.Flush();
        }

        private PipeResponse DispatchCommand(PipeCommand command)
        {
            switch (command.CommandType)
            {
                case PipeCommandTypes.Ping:
                    return HandlePing();

                case PipeCommandTypes.SaveSettings:
                    return HandleSaveSettings(command.Payload);

                case PipeCommandTypes.RecordServiceEntry:
                    return HandleRecordServiceEntry(command.Payload);

                case PipeCommandTypes.AddCatalogService:
                    return HandleAddCatalogService(command.Payload);

                case PipeCommandTypes.UpdateCatalogService:
                    return HandleUpdateCatalogService(command.Payload);

                case PipeCommandTypes.DeleteCatalogService:
                    return HandleDeleteCatalogService(command.Payload);

                default:
                    return new PipeResponse { Success = false, Message = "Unknown command: " + command.CommandType };
            }
        }

        private PipeResponse HandlePing()
        {
            return new PipeResponse { Success = true, Message = "PONG" };
        }

        private PipeResponse HandleSaveSettings(string payload)
        {
            try
            {
                var settings = IPCSerializer.Deserialize<Settings>(payload);
                _database.SaveSettings(settings);
                _database.LogAdminAction("SAVE_SETTINGS",
                    string.Format("ShopName={0}; BwRate={1:0.00}; ColorRate={2:0.00}",
                        settings.ShopName,
                        settings.BwPricePerPage,
                        settings.ColorPricePerPage));
                return new PipeResponse { Success = true, Message = "Settings saved." };
            }
            catch (Exception ex)
            {
                ServiceLogger.Log("SAVE_SETTINGS handler error.", ex);
                return new PipeResponse { Success = false, Message = ex.Message };
            }
        }

        private PipeResponse HandleRecordServiceEntry(string payload)
        {
            try
            {
                var entry = IPCSerializer.Deserialize<ServiceEntry>(payload);
                _database.RecordServiceEntry(entry);
                return new PipeResponse { Success = true, Message = "Service entry recorded." };
            }
            catch (Exception ex)
            {
                ServiceLogger.Log("RECORD_SERVICE_ENTRY handler error.", ex);
                return new PipeResponse { Success = false, Message = ex.Message };
            }
        }

        private PipeResponse HandleAddCatalogService(string payload)
        {
            try
            {
                var service = IPCSerializer.Deserialize<CatalogService>(payload);
                _database.AddCatalogService(service);
                return new PipeResponse { Success = true, Message = "Service added." };
            }
            catch (Exception ex)
            {
                ServiceLogger.Log("ADD_CATALOG_SERVICE handler error.", ex);
                return new PipeResponse { Success = false, Message = ex.Message };
            }
        }

        private PipeResponse HandleUpdateCatalogService(string payload)
        {
            try
            {
                var service = IPCSerializer.Deserialize<CatalogService>(payload);
                _database.UpdateCatalogService(service);
                return new PipeResponse { Success = true, Message = "Service updated." };
            }
            catch (Exception ex)
            {
                ServiceLogger.Log("UPDATE_CATALOG_SERVICE handler error.", ex);
                return new PipeResponse { Success = false, Message = ex.Message };
            }
        }

        private PipeResponse HandleDeleteCatalogService(string payload)
        {
            try
            {
                var id = int.Parse(payload);
                _database.DeleteCatalogService(id);
                return new PipeResponse { Success = true, Message = "Service deactivated." };
            }
            catch (Exception ex)
            {
                ServiceLogger.Log("DELETE_CATALOG_SERVICE handler error.", ex);
                return new PipeResponse { Success = false, Message = ex.Message };
            }
        }
    }
}
