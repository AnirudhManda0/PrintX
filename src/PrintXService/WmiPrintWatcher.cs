using System;
using System.Globalization;
using System.Management;
using System.Threading;
using PrintXCore;

namespace PrintXService
{
    internal sealed class WmiPrintWatcher : IDisposable
    {
        private const string QueryText = "SELECT * FROM __InstanceCreationEvent WITHIN 1 WHERE TargetInstance ISA 'Win32_PrintJob'";

        private readonly object _syncRoot = new object();
        private readonly Action<PrintJob> _onPrintJobDetected;
        private readonly ManualResetEventSlim _startupCompleted = new ManualResetEventSlim(false);
        private readonly ManualResetEventSlim _stopRequested = new ManualResetEventSlim(false);

        private Thread _watcherThread;
        private ManagementEventWatcher _watcher;
        private bool _disposed;

        public WmiPrintWatcher(Action<PrintJob> onPrintJobDetected)
        {
            _onPrintJobDetected = onPrintJobDetected ?? throw new ArgumentNullException(nameof(onPrintJobDetected));
        }

        public bool IsRunning { get; private set; }

        public bool NeedsRetry { get; private set; }

        public string LastStartError { get; private set; }

        public void Start()
        {
            lock (_syncRoot)
            {
                ThrowIfDisposed();

                if (_watcherThread != null && _watcherThread.IsAlive)
                {
                    return;
                }

                IsRunning = false;
                NeedsRetry = false;
                LastStartError = null;
                _startupCompleted.Reset();
                _stopRequested.Reset();

                _watcherThread = new Thread(WatcherLoop);
                _watcherThread.IsBackground = true;
                _watcherThread.Name = "PrintXWmiPrintWatcher";
                _watcherThread.SetApartmentState(ApartmentState.MTA);
                _watcherThread.Start();
            }

            if (!_startupCompleted.Wait(TimeSpan.FromSeconds(10)))
            {
                NeedsRetry = true;
                LastStartError = "WMI watcher startup timed out.";
                ServiceLogger.Log(LastStartError);
            }
        }

        public void Stop()
        {
            Thread watcherThread = null;

            lock (_syncRoot)
            {
                _stopRequested.Set();

                if (_watcher != null)
                {
                    try
                    {
                        _watcher.Stop();
                    }
                    catch (ManagementException ex)
                    {
                        ServiceLogger.Log("WMI watcher stop raised a ManagementException.", ex);
                    }
                    catch (Exception ex)
                    {
                        ServiceLogger.Log("WMI watcher stop raised an unexpected exception.", ex);
                    }
                }

                watcherThread = _watcherThread;
            }

            if (watcherThread != null && watcherThread.IsAlive)
            {
                watcherThread.Join(TimeSpan.FromSeconds(10));
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            Stop();
            _startupCompleted.Dispose();
            _stopRequested.Dispose();
            _disposed = true;
        }

        private void WatcherLoop()
        {
            ManagementEventWatcher watcher = null;

            try
            {
                var scope = new ManagementScope(@"\\.\root\cimv2");
                scope.Connect();

                var query = new WqlEventQuery(QueryText);
                watcher = new ManagementEventWatcher(scope, query);
                watcher.EventArrived += WatcherOnEventArrived;

                lock (_syncRoot)
                {
                    _watcher = watcher;
                }

                watcher.Start();
                IsRunning = true;
                NeedsRetry = false;
                LastStartError = null;
                ServiceLogger.Log("WMI watcher started.");
                ServiceLogger.Log("WMI watcher waiting for print jobs.");
                _startupCompleted.Set();

                _stopRequested.Wait();
            }
            catch (ManagementException ex)
            {
                NeedsRetry = true;
                LastStartError = ex.Message;
                ServiceLogger.Log("WMI watcher failed to start due to a ManagementException.", ex);
                _startupCompleted.Set();
            }
            catch (Exception ex)
            {
                NeedsRetry = true;
                LastStartError = ex.Message;
                ServiceLogger.Log("WMI watcher failed to start due to an unexpected exception.", ex);
                _startupCompleted.Set();
            }
            finally
            {
                IsRunning = false;

                if (watcher != null)
                {
                    try
                    {
                        watcher.EventArrived -= WatcherOnEventArrived;
                        watcher.Stop();
                    }
                    catch (ManagementException ex)
                    {
                        ServiceLogger.Log("WMI watcher cleanup raised a ManagementException.", ex);
                    }
                    catch (Exception ex)
                    {
                        ServiceLogger.Log("WMI watcher cleanup raised an unexpected exception.", ex);
                    }
                    finally
                    {
                        watcher.Dispose();
                    }
                }

                lock (_syncRoot)
                {
                    _watcher = null;
                    _watcherThread = null;
                }

                _startupCompleted.Set();
                ServiceLogger.Log("WMI watcher stopped.");
            }
        }

        private void WatcherOnEventArrived(object sender, EventArrivedEventArgs eventArgs)
        {
            try
            {
                var newEvent = eventArgs.NewEvent;
                var targetInstance = newEvent == null ? null : newEvent["TargetInstance"] as ManagementBaseObject;
                if (targetInstance == null)
                {
                    ServiceLogger.Log("WMI event arrived without a TargetInstance.");
                    return;
                }

                var printJob = BuildPrintJob(targetInstance);

                ServiceLogger.Log(string.Format(
                    "WMI Job: TotalPages={0}, Copies={1}, Effective={2}, Duplex={3}, Document={4}, Printer={5}",
                    printJob.RawTotalPages,
                    printJob.RawCopies,
                    printJob.Pages,
                    printJob.IsDuplex,
                    printJob.DocumentName ?? "Unknown",
                    printJob.PrinterName ?? "Unknown"));

                _onPrintJobDetected(printJob);
            }
            catch (ManagementException ex)
            {
                ServiceLogger.Log("WMI print event processing failed with a ManagementException.", ex);
            }
            catch (Exception ex)
            {
                ServiceLogger.Log("WMI print event processing failed with an unexpected exception.", ex);
            }
        }

        private static PrintJob BuildPrintJob(ManagementBaseObject targetInstance)
        {
            var missingFields = false;

            var name = ReadStringField(targetInstance, "Name", ref missingFields);
            var document = ReadStringField(targetInstance, "Document", ref missingFields);
            var owner = ReadStringField(targetInstance, "Owner", ref missingFields);
            var hostPrintQueue = ReadStringField(targetInstance, "HostPrintQueue", ref missingFields);
            var paperSize = ReadStringField(targetInstance, "PaperSize", ref missingFields);
            var rawColor = ReadObjectField(targetInstance, "Color", ref missingFields);
            var totalPages = ReadUInt32Field(targetInstance, "TotalPages", ref missingFields);
            var jobSizeBytes = ReadUInt32Field(targetInstance, "Size", ref missingFields);

            // Read the Copies field — some drivers expose copy count here
            // rather than multiplying it into TotalPages.
            var copiesMissing = false;
            var copies = ReadUInt32Field(targetInstance, "Copies", ref copiesMissing);
            if (copies <= 0)
            {
                copies = 1; // default to 1 copy if field is missing or zero
            }

            // Calculate effective page count: totalPages * copies.
            // This handles drivers that report TotalPages=1 with Copies=2
            // as well as drivers that report TotalPages=2 with Copies=1.
            var effectivePages = totalPages * Math.Max(copies, 1);

            // Read Duplex field — informational only, no billing impact.
            // Duplex uses ink on both sides; billing is always per page.
            // 1 sheet front+back = 2 pages billed. This is correct.
            var duplexMissing = false;
            var isDuplex = ReadBoolField(targetInstance, "Duplex", ref duplexMissing);

            if (totalPages <= 0)
            {
                missingFields = true;
            }

            if (jobSizeBytes <= 0)
            {
                missingFields = true;
            }

            var printerName = !string.IsNullOrWhiteSpace(hostPrintQueue)
                ? hostPrintQueue
                : ExtractPrinterName(name);

            if (string.IsNullOrWhiteSpace(printerName))
            {
                printerName = "Unknown Printer";
                missingFields = true;
            }

            return new PrintJob
            {
                OperatorId = string.IsNullOrWhiteSpace(owner) ? "SYSTEM" : owner,
                ComputerName = Environment.MachineName,
                PrinterName = printerName,
                DocumentName = string.IsNullOrWhiteSpace(document) ? "Unknown Document" : document,
                SourceJobKey = !string.IsNullOrWhiteSpace(name)
                    ? name
                    : printerName + "|" + DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture),
                Pages = effectivePages,
                PrintType = "black_and_white",
                PaperSize = string.IsNullOrWhiteSpace(paperSize) ? "Unknown" : paperSize,
                PricePerPage = 0m,
                TotalCost = 0m,
                NeedsReview = missingFields,
                DetectionLayer = 3,
                JobSizeBytes = jobSizeBytes,
                RawColor = rawColor,
                RawTotalPages = totalPages,
                RawCopies = copies,
                IsDuplex = isDuplex,
                Timestamp = DateTime.Now
            };
        }

        private static string ReadStringField(ManagementBaseObject targetInstance, string fieldName, ref bool missingFields)
        {
            object value;
            if (!TryGetFieldValue(targetInstance, fieldName, out value))
            {
                missingFields = true;
                return null;
            }

            if (value == null)
            {
                missingFields = true;
                return null;
            }

            var text = Convert.ToString(value, CultureInfo.InvariantCulture);
            if (string.IsNullOrWhiteSpace(text))
            {
                missingFields = true;
            }

            return text;
        }

        private static string ReadObjectField(ManagementBaseObject targetInstance, string fieldName, ref bool missingFields)
        {
            object value;
            if (!TryGetFieldValue(targetInstance, fieldName, out value))
            {
                missingFields = true;
                return null;
            }

            if (value == null)
            {
                missingFields = true;
                return null;
            }

            return Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        private static int ReadUInt32Field(ManagementBaseObject targetInstance, string fieldName, ref bool missingFields)
        {
            object value;
            if (!TryGetFieldValue(targetInstance, fieldName, out value))
            {
                missingFields = true;
                return 0;
            }

            if (value == null)
            {
                missingFields = true;
                return 0;
            }

            try
            {
                return Convert.ToInt32(value, CultureInfo.InvariantCulture);
            }
            catch
            {
                missingFields = true;
                return 0;
            }
        }

        private static bool ReadBoolField(ManagementBaseObject targetInstance, string fieldName, ref bool missingFields)
        {
            object value;
            if (!TryGetFieldValue(targetInstance, fieldName, out value))
            {
                missingFields = true;
                return false;
            }

            if (value == null)
            {
                missingFields = true;
                return false;
            }

            try
            {
                return Convert.ToBoolean(value);
            }
            catch
            {
                missingFields = true;
                return false;
            }
        }

        private static string ExtractPrinterName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return null;
            }

            var separatorIndex = name.LastIndexOf(',');
            if (separatorIndex <= 0)
            {
                return name.Trim();
            }

            return name.Substring(0, separatorIndex).Trim();
        }

        private static bool TryGetFieldValue(ManagementBaseObject targetInstance, string fieldName, out object value)
        {
            value = null;

            try
            {
                var propertyData = targetInstance.Properties[fieldName];
                if (propertyData == null)
                {
                    return false;
                }

                value = propertyData.Value;
                return true;
            }
            catch (ManagementException ex)
            {
                ServiceLogger.Log("WMI field lookup failed for '" + fieldName + "'.", ex);
                return false;
            }
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(WmiPrintWatcher));
            }
        }
    }
}
