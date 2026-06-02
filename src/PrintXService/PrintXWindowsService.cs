using System;
using System.IO;
using System.ServiceProcess;
using System.Threading;
using PrintXCore;

namespace PrintXService
{
    public sealed class PrintXWindowsService : ServiceBase
    {
        private readonly object _syncRoot = new object();
        private Thread _workerThread;
        private CancellationTokenSource _cancellationTokenSource;
        private Database _database;
        private string _databasePath;
        private WmiPrintWatcher _wmiPrintWatcher;
        private PipeServer _pipeServer;

        public PrintXWindowsService()
        {
            ServiceName = "PrintXSvc";
            CanStop = true;
        }

        protected override void OnStart(string[] args)
        {
            StartInternal(args);
        }

        protected override void OnStop()
        {
            StopInternal();
        }

        internal void StartForConsole(string[] args)
        {
            StartInternal(args);
        }

        internal void StopForConsole()
        {
            StopInternal();
        }

        internal bool IsWmiWatcherRunning
        {
            get
            {
                lock (_syncRoot)
                {
                    return _wmiPrintWatcher != null && _wmiPrintWatcher.IsRunning;
                }
            }
        }

        private void StartInternal(string[] args)
        {
            lock (_syncRoot)
            {
                if (_workerThread != null && _workerThread.IsAlive)
                {
                    ServiceLogger.Log("Start request ignored because the worker thread is already running.");
                    return;
                }

                var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                Environment.CurrentDirectory = baseDirectory;
                ServiceLogger.Initialize(baseDirectory);
                ServiceLogger.Log("Service start requested.");

                _databasePath = Path.Combine(baseDirectory, "data", "printx.db");
                _database = new Database(_databasePath);
                _database.Initialize();
                ServiceLogger.Log("Database initialized at " + _databasePath);

                _wmiPrintWatcher = new WmiPrintWatcher(HandlePrintJobDetected);
                _wmiPrintWatcher.Start();

                if (!_wmiPrintWatcher.IsRunning && _wmiPrintWatcher.NeedsRetry)
                {
                    ServiceLogger.Log("WMI watcher requires retry. Last start error: " + (_wmiPrintWatcher.LastStartError ?? "unknown"));
                }

                _cancellationTokenSource = new CancellationTokenSource();

                _pipeServer = new PipeServer(_database, _cancellationTokenSource.Token);
                _pipeServer.Start();

                _workerThread = new Thread(() => Run(_cancellationTokenSource.Token));
                _workerThread.IsBackground = true;
                _workerThread.Name = "PrintXServiceWorker";
                _workerThread.Start();

                ServiceLogger.Log("Worker thread started.");
            }
        }

        private void StopInternal()
        {
            lock (_syncRoot)
            {
                ServiceLogger.Log("Service stop requested.");

                if (_cancellationTokenSource != null)
                {
                    _cancellationTokenSource.Cancel();
                }

                if (_pipeServer != null)
                {
                    _pipeServer.Stop();
                    _pipeServer = null;
                }

                try
                {
                    if (_wmiPrintWatcher != null)
                    {
                        _wmiPrintWatcher.Stop();
                    }
                }
                finally
                {
                    if (_wmiPrintWatcher != null)
                    {
                        _wmiPrintWatcher.Dispose();
                        _wmiPrintWatcher = null;
                    }
                }

                if (_workerThread != null && _workerThread.IsAlive)
                {
                    if (!_workerThread.Join(TimeSpan.FromSeconds(15)))
                    {
                        ServiceLogger.Log("Worker thread did not stop within the expected timeout.");
                    }
                }

                if (_cancellationTokenSource != null)
                {
                    _cancellationTokenSource.Dispose();
                    _cancellationTokenSource = null;
                }

                if (_database != null)
                {
                    _database.Dispose();
                    _database = null;
                }

                _workerThread = null;
                ServiceLogger.Log("Service stopped cleanly.");
            }
        }

        private void Run(CancellationToken cancellationToken)
        {
            try
            {
                ServiceLogger.Log("Worker loop entered.");

                while (!cancellationToken.IsCancellationRequested)
                {
                    ServiceLogger.Log("Service running...");
                    if (cancellationToken.WaitHandle.WaitOne(TimeSpan.FromSeconds(5)))
                    {
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                ServiceLogger.Log("Worker loop failed.", ex);
                throw;
            }
            finally
            {
                ServiceLogger.Log("Worker loop exited.");
            }
        }

        private void HandlePrintJobDetected(PrintJob rawJob)
        {
            ProcessDetectedJob(rawJob);
        }

        internal void ProcessDetectedJob(PrintJob rawJob)
        {
            if (rawJob == null)
            {
                return;
            }

            try
            {
                if (_database == null)
                {
                    ServiceLogger.Log("Detected a print job before the database was ready.");
                    return;
                }

                var detectionResult = ColorDetectionStrategy.Classify(rawJob);
                rawJob.PrintType = detectionResult.PrintType;
                rawJob.NeedsReview = rawJob.NeedsReview || detectionResult.NeedsReview;
                rawJob.DetectionLayer = detectionResult.DetectionLayer;

                var settings = _database.GetSettings();
                rawJob.PricePerPage = string.Equals(rawJob.PrintType, "color", StringComparison.OrdinalIgnoreCase)
                    ? settings.ColorPricePerPage
                    : settings.BwPricePerPage;
                rawJob.TotalCost = BillingEngine.CalculateCost(rawJob.Pages, rawJob.PricePerPage);

                var rowId = _database.AddPrintJob(rawJob);
                ServiceLogger.Log(string.Format(
                    "Print job recorded. RowId={0}; Printer={1}; Document={2}; Pages={3}; Type={4}; NeedsReview={5}; Layer={6}; Duplex={7}",
                    rowId,
                    rawJob.PrinterName ?? "Unknown Printer",
                    rawJob.DocumentName ?? "Unknown Document",
                    rawJob.Pages,
                    rawJob.PrintType,
                    rawJob.NeedsReview,
                    rawJob.DetectionLayer,
                    rawJob.IsDuplex));

                if ((rawJob.SourceJobKey ?? string.Empty).StartsWith("inject-test-", StringComparison.OrdinalIgnoreCase))
                {
                    ServiceLogger.Log("TEST JOB COMPLETE - ID: " + rowId);
                    Console.WriteLine("TEST JOB COMPLETE - ID: " + rowId);
                }
            }
            catch (Exception ex)
            {
                ServiceLogger.Log("Failed to store detected print job.", ex);
            }
        }
    }
}
