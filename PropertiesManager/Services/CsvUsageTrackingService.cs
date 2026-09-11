using PropertiesManager.Constants;
using PropertiesManager.Model;
using System;
using System.IO;
using System.Text;

namespace PropertiesManager.Services
{
    public class CsvUsageTrackingService : IUsageTrackingService
    {
        public void LogUsage(PropertiesUsageRecord record)
        {
            try
            {
                string filePath = GetCsvFilePath(record.ApiName);
                EnsureDirectoryExists(filePath);

                bool fileExists = File.Exists(filePath);

                using (var writer = new StreamWriter(filePath, append: true, Encoding.UTF8))
                {
                    if (!fileExists)
                        writer.WriteLine(PropertiesUsageRecord.CsvHeader());
                    writer.WriteLine(record.ToCsvLine());
                }
            }
            catch (Exception ex)
            {
                LogToFallback(record, ex);
            }
        }

        public string GetCsvFilePath(string apiName)
        {
            string basePath = Directory.Exists(UsageTrackingConstants.BASE_PATH)
                ? UsageTrackingConstants.BASE_PATH
                : UsageTrackingConstants.FALLBACK_PATH;

            return Path.Combine(basePath, UsageTrackingConstants.GetMonthlyFolder(), UsageTrackingConstants.GetCsvFileName(apiName));
        }

        private void EnsureDirectoryExists(string filePath)
        {
            string directory = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);
        }

        private void LogToFallback(PropertiesUsageRecord record, Exception ex)
        {
            try
            {
                string fallbackPath = Path.Combine(
                    UsageTrackingConstants.FALLBACK_PATH,
                    UsageTrackingConstants.GetMonthlyFolder(),
                    $"error-{UsageTrackingConstants.GetCsvFileName(record.ApiName)}");

                EnsureDirectoryExists(fallbackPath);

                using (var writer = new StreamWriter(fallbackPath, append: true, Encoding.UTF8))
                {
                    writer.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss},Error logging usage: {ex.Message}");
                    writer.WriteLine(record.ToCsvLine());
                }
            }
            catch
            {
                // Silent fail — usage tracking must never surface an error to the user.
            }
        }
    }
}
