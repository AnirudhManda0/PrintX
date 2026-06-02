using System;
using System.Configuration;
using System.IO;

namespace PrintXAdmin
{
    internal static class DatabasePathResolver
    {
        internal static string ResolveDatabasePath()
        {
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;

            var iniPath = Path.Combine(baseDirectory, "printx.ini");
            var iniValue = TryReadIniSetting(iniPath, "database_path");
            if (!string.IsNullOrWhiteSpace(iniValue))
            {
                return Path.GetFullPath(iniValue);
            }

            var configuredPath = ConfigurationManager.AppSettings["DatabasePath"];
            if (!string.IsNullOrWhiteSpace(configuredPath))
            {
                return Path.GetFullPath(configuredPath);
            }

            return Path.Combine(baseDirectory, "data", "printx.db");
        }

        private static string TryReadIniSetting(string iniPath, string key)
        {
            if (!File.Exists(iniPath))
            {
                return null;
            }

            foreach (var rawLine in File.ReadAllLines(iniPath))
            {
                var line = rawLine == null ? string.Empty : rawLine.Trim();
                if (line.Length == 0 || line.StartsWith(";") || line.StartsWith("#") || line.StartsWith("["))
                {
                    continue;
                }

                var separatorIndex = line.IndexOf('=');
                if (separatorIndex <= 0)
                {
                    continue;
                }

                var currentKey = line.Substring(0, separatorIndex).Trim();
                if (!string.Equals(currentKey, key, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var value = line.Substring(separatorIndex + 1).Trim();
                return string.IsNullOrWhiteSpace(value) ? null : value;
            }

            return null;
        }
    }
}
