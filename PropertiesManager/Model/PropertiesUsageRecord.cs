using System;

namespace PropertiesManager.Model
{
    /// <summary>
    /// One usage-tracking record for a single successful Controller.Apply or Controller.StdApply run.
    /// </summary>
    public class PropertiesUsageRecord
    {
        // Standard fields
        public string ApiName { get; set; }
        public string EngineerName { get; set; }
        public string Version { get; set; }
        public DateTime UsedTime { get; set; }
        public string ComputerName { get; set; }
        public string SessionId { get; set; }
        public string Status { get; set; }

        // Time-saving calculation
        public double ManualTimeSeconds { get; set; }
        public double ActualDurationSeconds { get; set; }
        public double TimeSavingSeconds { get; set; }

        // App-specific fields
        public string OperationType { get; set; } // "Apply" or "StdApply"
        public string PartType { get; set; }
        public string ItemName { get; set; }
        public string DrawingCode { get; set; }
        public string StandardPartItemName { get; set; }
        public string ModelName { get; set; }
        public string PartName { get; set; }

        public string ToCsvLine()
        {
            return $"{ApiName},{EngineerName},{Version},{UsedTime:yyyy-MM-dd HH:mm:ss},{ComputerName}," +
                   $"{SessionId},{Status}," +
                   $"{ManualTimeSeconds:F2},{ActualDurationSeconds:F2},{TimeSavingSeconds:F2}," +
                   $"{EscapeCsvField(OperationType ?? "")},{EscapeCsvField(PartType ?? "")},{EscapeCsvField(ItemName ?? "")}," +
                   $"{EscapeCsvField(DrawingCode ?? "")},{EscapeCsvField(StandardPartItemName ?? "")}," +
                   $"{EscapeCsvField(ModelName ?? "")},{EscapeCsvField(PartName ?? "")}";
        }

        public static string CsvHeader()
        {
            return "ApiName,EngineerName,Version,UsedTime,ComputerName,SessionId,Status," +
                   "ManualTimeSeconds,ActualDurationSeconds,TimeSavingSeconds," +
                   "OperationType,PartType,ItemName,DrawingCode,StandardPartItemName," +
                   "ModelName,PartName";
        }

        private string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return "";
            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
                return "\"" + field.Replace("\"", "\"\"") + "\"";
            return field;
        }
    }
}
