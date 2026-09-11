using PropertiesManager.Model;

namespace PropertiesManager.Services
{
    public interface IUsageTrackingService
    {
        void LogUsage(PropertiesUsageRecord record);
    }
}
