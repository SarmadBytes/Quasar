using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace Quasar.Common.Logging
{
    /// <summary>
    /// Small file/debug logger for conference PoC diagnostics. Do not log keystrokes,
    /// recovered credentials, file contents, or other sensitive payloads.
    /// </summary>
    public static class DemoLogger
    {
        private static readonly object Sync = new object();

        private static readonly string LogDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "QuasarPoC");

        private static readonly string LogFile = Path.Combine(LogDirectory, "quasar-poc.log");

        public static void Info(string message) => Write("INFO", message, null);

        public static void Warn(string message, Exception ex = null) => Write("WARN", message, ex);

        public static void Error(string message, Exception ex = null) => Write("ERROR", message, ex);

        private static void Write(string level, string message, Exception ex)
        {
            var line = new StringBuilder();
            line.Append(DateTime.UtcNow.ToString("o"));
            line.Append(" [");
            line.Append(level);
            line.Append("] ");
            line.Append(message ?? string.Empty);
            if (ex != null)
            {
                line.Append(" | ");
                line.Append(ex.GetType().Name);
                line.Append(": ");
                line.Append(ex.Message);
            }

            var text = line.ToString();
            Debug.WriteLine(text);

            try
            {
                lock (Sync)
                {
                    Directory.CreateDirectory(LogDirectory);
                    File.AppendAllText(LogFile, text + Environment.NewLine);
                }
            }
            catch
            {
                // Logging must never throw into the networking path.
            }
        }
    }
}
