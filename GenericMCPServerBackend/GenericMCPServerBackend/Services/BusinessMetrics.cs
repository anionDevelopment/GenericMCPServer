using GenericMCPServerBackend.Core.Constants;
using GenericMCPServerBackend.Core.Model;
using Prometheus;
using System;

namespace GenericMCPServerBackend.Core.Services
{
    /// <summary>
    /// Implements <see cref="IBusinessMetrics"/> using the default registry of prometheus-net, so that the metrics are
    /// published by the metrics-endpoint of the application.
    /// </summary>
    public class BusinessMetrics : IBusinessMetrics
    {
        private readonly Gauge _ToolCalls;
        private readonly Gauge _ToolLastCall;

        /// <summary>
        /// Initializes a new instance of <see cref="BusinessMetrics"/> and registers all business-level metrics.
        /// </summary>
        public BusinessMetrics()
        {
            this._ToolCalls = Metrics.CreateGauge(CodeUnitSpecificConstants.MetricsNameToolCalls, "Amount of calls of a declared tool since the server started.", CodeUnitSpecificConstants.MetricsLabelMCPServer, CodeUnitSpecificConstants.MetricsLabelToolName);
            this._ToolLastCall = Metrics.CreateGauge(CodeUnitSpecificConstants.MetricsNameToolLastCall, "Point in time of the last call of a declared tool as unix-timestamp in seconds. A tool which was not called yet has no value.", CodeUnitSpecificConstants.MetricsLabelMCPServer, CodeUnitSpecificConstants.MetricsLabelToolName);
        }

        /// <inheritdoc />
        public void SetToolCallStatistic(ToolCallStatistic toolCallStatistic)
        {
            this._ToolCalls.WithLabels(toolCallStatistic.UrlNamespace, toolCallStatistic.ToolName).Set(toolCallStatistic.AmountOfCalls);
            if (toolCallStatistic.LastCallInUTC.HasValue)
            {
                this._ToolLastCall.WithLabels(toolCallStatistic.UrlNamespace, toolCallStatistic.ToolName).Set(new DateTimeOffset(toolCallStatistic.LastCallInUTC.Value, TimeSpan.Zero).ToUnixTimeMilliseconds() / 1000d);
            }
        }
    }
}
