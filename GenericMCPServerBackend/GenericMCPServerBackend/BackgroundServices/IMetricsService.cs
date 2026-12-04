using GRYLibrary.Core.APIServer.BaseServices;

namespace GenericMCPServerBackend.Core.BackgroundServices
{
    /// <summary>
    /// Marker interface for the metrics background service.
    /// Implementations periodically update the gauges of <see cref="Services.IBusinessMetrics"/>.
    /// </summary>
    public interface IMetricsService : IIteratingBackgroundService
    {
    }
}
