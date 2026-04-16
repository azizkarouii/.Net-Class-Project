using DashboardData.Models;
namespace DashboardData.Services
{
    public interface ISensorService
    {
        Task<List<SensorData>> GetSensorsAsync();
        Task AddSensorAsync(SensorData sensorData);
        Task<List<LocationStat>> GetAverageValueByLocationAsync();
        Task<List<LocationCountStat>> GetSensorCountByLocationAsync();
        Task<List<SensorData>> GetCriticalSensorsAsync(double threshold);
        Task<int> GetTotalCountAsync();
        Task<double> GetAverageValueAsync();
        Task<double> GetMaxValueAsync();

        Task<List<Location>> GetLocationsAsync();
        Task<SensorData?> GetSensorByIdAsync(int id);
        Task UpdateSensorAsync(SensorData sensor);
        Task DeleteSensorAsync(int id);

    }
}
