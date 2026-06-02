using System;
using System.IO;
using System.Text;

namespace PrintXService
{
    internal static class ServiceLogger
    {
        private static readonly object SyncRoot = new object();
        private static string _logFilePath;

        public static void Initialize(string baseDirectory)
        {
            var root = string.IsNullOrWhiteSpace(baseDirectory)
                ? AppDomain.CurrentDomain.BaseDirectory
                : baseDirectory;

            var logDirectory = Path.Combine(root, "logs");
            Directory.CreateDirectory(logDirectory);
            _logFilePath = Path.Combine(logDirectory, "printx-service.log");
        }

        public static void Log(string message, Exception exception = null)
        {
            lock (SyncRoot)
            {
                if (string.IsNullOrWhiteSpace(_logFilePath))
                {
                    Initialize(AppDomain.CurrentDomain.BaseDirectory);
                }

                var builder = new StringBuilder();
                builder.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                builder.Append(" | ");
                builder.Append(message ?? string.Empty);

                if (exception != null)
                {
                    builder.Append(" | ");
                    builder.Append(exception.GetType().FullName);
                    builder.Append(": ");
                    builder.Append(exception.Message);
                }

                builder.AppendLine();

                File.AppendAllText(_logFilePath, builder.ToString(), Encoding.UTF8);

                if (Environment.UserInteractive)
                {
                    Console.WriteLine(builder.ToString().TrimEnd());
                }
            }
        }
    }
}
