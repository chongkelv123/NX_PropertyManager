using PropertiesManager.Constants;
using PropertiesManager.Model;
using PropertiesManager.Services;
using PropertiesManager.View;
using System;
using System.Diagnostics;

namespace PropertiesManager.Control
{
    public class Controller
    {
        private UserForm uf;
        private NxDrawing drawing;

        private bool debugMode = false;

        public Controller()
        {
            if(debugMode)
                System.Diagnostics.Debugger.Launch();

            uf = new UserForm(this);
            drawing = new NxDrawing(this);

            uf.Show();
        }

        public void Apply()
        {
            Stopwatch usageStopwatch = Stopwatch.StartNew();

            var title_infos = drawing.GetAttributesInfos(
                    NxDrawing.CATEGORY_TITLE,
                    drawing.GetTitle_KeyValue());

            drawing.SetAttributes(title_infos);

            var tool_infos = drawing.GetAttributesInfos(NxDrawing.CATEGORY_TOOL, drawing.GetTool_KeyValue());
            drawing.SetAttributes(tool_infos);

            drawing.DeleteStdPartAttribute();

            usageStopwatch.Stop();
            LogUsage("Apply", UsageTrackingConstants.MANUAL_TIME_APPLY_SECONDS, usageStopwatch.Elapsed.TotalSeconds);
        }

        public void StdApply()
        {
            Stopwatch usageStopwatch = Stopwatch.StartNew();

            var tool_infos = drawing.GetAttributesInfos(
                NxDrawing.CATEGORY_TOOL,
                drawing.GetStandardPart_KeyValue());
            drawing.SetAttributes(tool_infos);

            usageStopwatch.Stop();
            LogUsage("StdApply", UsageTrackingConstants.MANUAL_TIME_STDAPPLY_SECONDS, usageStopwatch.Elapsed.TotalSeconds);
        }

        /// <summary>
        /// Builds and persists one usage-tracking record for a successful Apply/StdApply run.
        /// EngineerName/ModelName/PartName are read live off the work part's TITLEBLOCK attributes
        /// via <see cref="AttributeManagerService"/> (that part is exactly what SetAttributes just
        /// wrote to). Never throws — any failure here must not affect the run's success result.
        /// </summary>
        private void LogUsage(string operationType, double manualTimeSeconds, double actualDurationSeconds)
        {
            try
            {
                var workPart = drawing.WorkPart;
                string designer = AttributeManagerService.GetDesignBy(workPart);

                var record = new PropertiesUsageRecord
                {
                    ApiName = UsageTrackingConstants.API_NAME,
                    EngineerName = !string.IsNullOrEmpty(designer) ? designer : Environment.UserName,
                    Version = GetApiVersion(),
                    UsedTime = DateTime.Now,
                    ComputerName = Environment.MachineName,
                    SessionId = Guid.NewGuid().ToString(),
                    Status = "Success",
                    ManualTimeSeconds = manualTimeSeconds,
                    ActualDurationSeconds = actualDurationSeconds,
                    TimeSavingSeconds = manualTimeSeconds - actualDurationSeconds,
                    OperationType = operationType,
                    PartType = uf.TextPartType,
                    ItemName = uf.TextItemName,
                    DrawingCode = uf.TextDwgCode,
                    StandardPartItemName = uf.TextStandardPartItemName,
                    ModelName = AttributeManagerService.GetModelName(workPart) ?? "",
                    PartName = AttributeManagerService.GetPartName(workPart) ?? ""
                };

                UsageTracker.LogUsage(record);
            }
            catch
            {
                // Silent fail - don't disrupt main functionality
            }
        }

        private string GetApiVersion()
        {
            try
            {
                var assembly = System.Reflection.Assembly.GetExecutingAssembly();
                return assembly.GetName().Version?.ToString() ?? "1.1.0.0";
            }
            catch
            {
                return "1.1.0.0";
            }
        }

        public UserForm GetUserForm()
        {
            return uf;
        }

        public NxDrawing GetDrawing()
        {
            return drawing;
        }
    }
}
