using System;
using System.IO;

namespace PropertiesManager.Constants
{
    public static class UsageTrackingConstants
    {
        public const string API_NAME = "PropertiesManager";

        // Manual (pre-automation) time to fill in one part's properties by hand in NX's attribute
        // editor. The auto-side time is NOT a fixed constant — it is measured live per run via
        // Stopwatch (ActualDurationSeconds on PropertiesUsageRecord). Apply and StdApply set
        // different attribute sets, so each gets its own manual-time baseline.
        public const double MANUAL_TIME_APPLY_SECONDS = 1200.0;
        public const double MANUAL_TIME_STDAPPLY_SECONDS = 600.0;

        public const string BASE_PATH = @"\\SPL-SMB\DE\Common\SGA\3DA setup folder\logs\usage_logs";
        public static readonly string FALLBACK_PATH = Path.Combine(@"D:\NXCUSTOM\logs\usage_logs", API_NAME);
        public const string CSV_EXTENSION = ".csv";

        public static string GetMonthlyFolder() => DateTime.Now.ToString("yyyy-MM");
        public static string GetCsvFileName(string apiName) => $"{GetMonthlyFolder()}-{apiName}{CSV_EXTENSION}";
    }
}
