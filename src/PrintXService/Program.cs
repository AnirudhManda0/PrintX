using System;
using System.ServiceProcess;
using System.Threading;
using PrintXCore;

namespace PrintXService
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            if (Environment.UserInteractive || HasArgument(args, "--console"))
            {
                return RunConsoleMode(args);
            }

            ServiceBase.Run(new ServiceBase[]
            {
                new PrintXWindowsService()
            });

            return 0;
        }

        private static int RunConsoleMode(string[] args)
        {
            var service = new PrintXWindowsService();
            var duration = GetDuration(args);
            var injectTestJob = HasArgument(args, "--inject-test-job");

            try
            {
                service.StartForConsole(args);
                Console.WriteLine(service.IsWmiWatcherRunning
                    ? "WMI watcher is active and waiting for print jobs."
                    : "WMI watcher is not active. Check printx-service.log for details.");

                if (injectTestJob)
                {
                    Console.WriteLine("Waiting 2 seconds for full initialization before injecting test job...");
                    Thread.Sleep(2000);
                    InjectTestJob(service);
                }

                if (duration.HasValue)
                {
                    Console.WriteLine("PrintXService console validation mode running for {0} seconds.", (int)duration.Value.TotalSeconds);
                    Thread.Sleep(duration.Value);
                }
                else
                {
                    Console.WriteLine("PrintXService console validation mode running. Press Enter to stop.");
                    Console.ReadLine();
                }

                service.StopForConsole();
                return 0;
            }
            catch (Exception ex)
            {
                ServiceLogger.Log("Console validation mode failed.", ex);
                Console.Error.WriteLine(ex);
                service.StopForConsole();
                return 1;
            }
        }

        private static void InjectTestJob(PrintXWindowsService service)
        {
            ServiceLogger.Log("TEST JOB INJECTED - processing through pipeline");
            Console.WriteLine("TEST JOB INJECTED - processing through pipeline");

            // Simulate a 2-copy duplex scenario: 1 page document printed 2 times, duplex on.
            // effectivePages = 1 * 2 = 2 pages.
            // Duplex is informational only — billing is always per page.
            var rawTotalPages = 1;
            var rawCopies = 2;
            var effectivePages = rawTotalPages * rawCopies;

            var testJob = new PrintJob
            {
                PrinterName = "TEST-VIRTUAL-PRINTER",
                DocumentName = "test-inject-document.pdf",
                OperatorId = "TEST-OPERATOR",
                ComputerName = Environment.MachineName,
                Pages = effectivePages,
                JobSizeBytes = 450000,
                RawColor = "",
                PaperSize = "A4",
                SourceJobKey = "inject-test-" + DateTime.Now.Ticks.ToString(),
                NeedsReview = false,
                DetectionLayer = 3,
                PrintType = "black_and_white",
                RawTotalPages = rawTotalPages,
                RawCopies = rawCopies,
                IsDuplex = true,
                Timestamp = DateTime.Now
            };

            ServiceLogger.Log(string.Format(
                "WMI Job: TotalPages={0}, Copies={1}, Effective={2}, Duplex={3}, Document={4}, Printer={5}",
                testJob.RawTotalPages,
                testJob.RawCopies,
                testJob.Pages,
                testJob.IsDuplex,
                testJob.DocumentName,
                testJob.PrinterName));

            service.ProcessDetectedJob(testJob);
        }

        private static bool HasArgument(string[] args, string expected)
        {
            if (args == null)
            {
                return false;
            }

            foreach (var arg in args)
            {
                if (string.Equals(arg, expected, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static TimeSpan? GetDuration(string[] args)
        {
            if (args == null)
            {
                return null;
            }

            for (var index = 0; index < args.Length; index++)
            {
                var arg = args[index];
                if (string.Equals(arg, "--duration-seconds", StringComparison.OrdinalIgnoreCase) && index + 1 < args.Length)
                {
                    int seconds;
                    if (int.TryParse(args[index + 1], out seconds) && seconds > 0)
                    {
                        return TimeSpan.FromSeconds(seconds);
                    }
                }
                else if (arg != null && arg.StartsWith("--duration-seconds=", StringComparison.OrdinalIgnoreCase))
                {
                    var value = arg.Substring("--duration-seconds=".Length);
                    int seconds;
                    if (int.TryParse(value, out seconds) && seconds > 0)
                    {
                        return TimeSpan.FromSeconds(seconds);
                    }
                }
            }

            return null;
        }
    }
}
