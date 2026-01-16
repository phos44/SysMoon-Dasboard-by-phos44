using System;
using System.IO;

namespace SysMonDashboard.Services
{
    /// Логгер для записи ошибок в файл
    public static class Logger
    {
        private static readonly string LogDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SysMonDashboard",
            "logs");

        static Logger()
        {
            try
            {
                if (!Directory.Exists(LogDirectory))
                {
                    Directory.CreateDirectory(LogDirectory);
                }
            }
            catch
            {
                // Если не удалось создать директорию, логирование будет пропущено
            }
        }

        public static void LogError(string message)
        {
            try
            {
                var logFile = Path.Combine(LogDirectory, $"error_{DateTime.Now:yyyyMMdd}.log");
                var logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR: {message}{Environment.NewLine}";
                File.AppendAllText(logFile, logMessage);
            }
            catch
            {
                // Игнорируем ошибки записи в лог
            }
        }

        public static void LogInfo(string message)
        {
            try
            {
                var logFile = Path.Combine(LogDirectory, $"info_{DateTime.Now:yyyyMMdd}.log");
                var logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] INFO: {message}{Environment.NewLine}";
                File.AppendAllText(logFile, logMessage);
            }
            catch
            {
                // Игнорируем ошибки записи в лог
            }
        }
    }
}

