using System;
using System.IO;
using System.IO.Pipes;
using System.Text;
using PrintXCore;

namespace PrintXAdmin
{
    public sealed class PipeClient
    {
        private const string PipeName = "PrintXServicePipe";
        private const int DefaultTimeoutMs = 5000;

        public PipeResponse SendCommand(PipeCommand command, int timeoutMs = DefaultTimeoutMs)
        {
            try
            {
                using (var pipe = new NamedPipeClientStream(".", PipeName, PipeDirection.InOut))
                {
                    pipe.Connect(timeoutMs);

                    var writer = new StreamWriter(pipe);
                    writer.AutoFlush = true;
                    var reader = new StreamReader(pipe);

                    var json = IPCSerializer.Serialize(command);
                    writer.WriteLine(json);

                    var responseLine = reader.ReadLine();
                    if (string.IsNullOrWhiteSpace(responseLine))
                    {
                        return new PipeResponse
                        {
                            Success = false,
                            Message = "No response received from PrintX Service."
                        };
                    }

                    return IPCSerializer.Deserialize<PipeResponse>(responseLine);
                }
            }
            catch (TimeoutException)
            {
                return new PipeResponse
                {
                    Success = false,
                    Message = "PrintX Service is not running. Please start the service and try again."
                };
            }
            catch (IOException ex)
            {
                return new PipeResponse
                {
                    Success = false,
                    Message = "Communication error with PrintX Service: " + ex.Message
                };
            }
            catch (UnauthorizedAccessException)
            {
                return new PipeResponse
                {
                    Success = false,
                    Message = "PrintX Service is not running or not accessible. Please start the service from the Services tab."
                };
            }
            catch (Exception ex)
            {
                return new PipeResponse
                {
                    Success = false,
                    Message = "Unexpected error: " + ex.Message
                };
            }
        }

        public PipeResponse Ping()
        {
            return SendCommand(new PipeCommand
            {
                CommandType = PipeCommandTypes.Ping,
                Payload = ""
            });
        }

        public PipeResponse SaveSettings(Settings settings)
        {
            return SendCommand(new PipeCommand
            {
                CommandType = PipeCommandTypes.SaveSettings,
                Payload = IPCSerializer.Serialize(settings)
            });
        }

        public PipeResponse RecordServiceEntry(ServiceEntry entry)
        {
            return SendCommand(new PipeCommand
            {
                CommandType = PipeCommandTypes.RecordServiceEntry,
                Payload = IPCSerializer.Serialize(entry)
            });
        }

        public PipeResponse AddCatalogService(CatalogService service)
        {
            return SendCommand(new PipeCommand
            {
                CommandType = PipeCommandTypes.AddCatalogService,
                Payload = IPCSerializer.Serialize(service)
            });
        }

        public PipeResponse UpdateCatalogService(CatalogService service)
        {
            return SendCommand(new PipeCommand
            {
                CommandType = PipeCommandTypes.UpdateCatalogService,
                Payload = IPCSerializer.Serialize(service)
            });
        }

        public PipeResponse DeleteCatalogService(int id)
        {
            return SendCommand(new PipeCommand
            {
                CommandType = PipeCommandTypes.DeleteCatalogService,
                Payload = id.ToString()
            });
        }
    }
}
