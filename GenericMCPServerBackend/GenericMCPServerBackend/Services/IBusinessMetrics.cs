using GenericMCPServerBackend.Core.Model;

namespace GenericMCPServerBackend.Core.Services
{
    /// <summary>
    /// Holds the business-level Prometheus-metrics of this codeunit, so that every part of the application which produces
    /// a value of such a metric reports it at one central place.
    /// </summary>
    public interface IBusinessMetrics
    {
        /// <summary>
        /// Sets how often the tool of the given statistic was called and when that happened the last time.
        /// </summary>
        /// <param name="toolCallStatistic">The statistic of one declared tool.</param>
        public void SetToolCallStatistic(ToolCallStatistic toolCallStatistic);
    }
}
