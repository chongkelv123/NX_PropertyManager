using PropertiesManager.Model;
using System;

namespace PropertiesManager.Services
{
    public static class UsageTracker
    {
        private static readonly Lazy<IUsageTrackingService> _service
            = new Lazy<IUsageTrackingService>(() => new CsvUsageTrackingService());

        public static void LogUsage(PropertiesUsageRecord record)
        {
            try { _service.Value.LogUsage(record); } catch { }
        }
    }
}
