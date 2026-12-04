using GenericMCPServerBackend.Core.Constants;
using GenericMCPServerBackend.Core.Model;
using GenericMCPServerBackend.Core.Services;
using GRYLibrary.Core.APIServer.BaseServices;
using GRYLibrary.Core.APIServer.Services.Logger;
using GRYLibrary.Core.APIServer.Settings;
using System;

namespace GenericMCPServerBackend.Core.BackgroundServices
{
    /// <summary>
    /// Periodically transfers the statistics of the tool-calls from <see cref="IBusinessLogicService"/> into the gauges of
    /// <see cref="IBusinessMetrics"/>. It decides nothing itself: what a call is and how it is counted is decided by the
    /// business-logic-service.
    /// </summary>
    public class MetricsService : IteratingBackgroundService, IMetricsService
    {
        private readonly IBusinessLogicService _BusinessLogicService;
        private readonly IBusinessMetrics _BusinessMetrics;

        /// <summary>
        /// Initializes a new instance of <see cref="MetricsService"/>.
        /// </summary>
        /// <param name="constants">Application-wide constants used to retrieve the execution mode.</param>
        /// <param name="logger">Logger passed to the base class.</param>
        /// <param name="businessLogicService">Service which states how often the declared tools were called.</param>
        /// <param name="businessMetrics">The business-level metrics which are updated by this service.</param>
        public MetricsService(IApplicationConstants<CodeUnitSpecificConstants> constants, IServerLog logger, IBusinessLogicService businessLogicService, IBusinessMetrics businessMetrics) : base(constants.ExecutionMode, logger.Logger)
        {
            this.Enabled = true;
            this.AdditionalDelay = TimeSpan.FromMinutes(1);
            this._BusinessLogicService = businessLogicService;
            this._BusinessMetrics = businessMetrics;
        }

        /// <summary>
        /// Queries the statistics of the tool-calls and updates the business-level gauges.
        /// Any exception raised during the calculation is caught and logged without propagating.
        /// </summary>
        public void CalculateHealthAndMetrics()
        {
            try
            {
                foreach (ToolCallStatistic toolCallStatistic in this._BusinessLogicService.GetToolCallStatistics())
                {
                    this._BusinessMetrics.SetToolCallStatistic(toolCallStatistic);
                }
            }
            catch (Exception exception)
            {
                this._Logger.Log("Error while calculating metrics", exception);
            }
        }

        /// <inheritdoc />
        protected override void Run()
        {
            this.CalculateHealthAndMetrics();
        }
    }
}
