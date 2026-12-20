using GenericMCPServerBackend.Core.BackgroundServices;
using GenericMCPServerBackend.Core.Constants;
using GenericMCPServerBackend.Core.Model;
using GenericMCPServerBackend.Core.Services;
using GRYLibrary.Core.APIServer.ExecutionModes;
using GRYLibrary.Core.APIServer.Services.Logger;
using GRYLibrary.Core.APIServer.Settings;
using GRYLibrary.Core.Logging.GRYLogger;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace GenericMCPServerBackend.Tests.Testcases.BackgroundServices
{
    [TestClass]
    public class MetricsServiceTests
    {
        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void CalculateHealthAndMetricsPublishesTheStatisticOfEveryTool()
        {
            // arrange
            Mock<IApplicationConstants<CodeUnitSpecificConstants>> constantsMock = new Mock<IApplicationConstants<CodeUnitSpecificConstants>>();
            constantsMock.Setup(constants => constants.ExecutionMode).Returns(TestRun.Instance);
            Mock<IServerLog> logMock = new Mock<IServerLog>();
            logMock.Setup(log => log.Logger).Returns(new Mock<IGRYLog>().Object);
            ToolCallStatistic calledTool = new ToolCallStatistic("Server1", "tool1", 3, new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc));
            ToolCallStatistic notCalledTool = new ToolCallStatistic("Server2", "tool1", 0, null);
            Mock<IBusinessLogicService> businessLogicServiceMock = new Mock<IBusinessLogicService>();
            businessLogicServiceMock.Setup(service => service.GetToolCallStatistics()).Returns(new List<ToolCallStatistic>() { calledTool, notCalledTool });
            Mock<IBusinessMetrics> businessMetricsMock = new Mock<IBusinessMetrics>();
            MetricsService metricsService = new MetricsService(constantsMock.Object, logMock.Object, businessLogicServiceMock.Object, businessMetricsMock.Object);

            // act
            metricsService.CalculateHealthAndMetrics();

            // assert
            businessMetricsMock.Verify(businessMetrics => businessMetrics.SetToolCallStatistic(calledTool), Times.Once);
            businessMetricsMock.Verify(businessMetrics => businessMetrics.SetToolCallStatistic(notCalledTool), Times.Once);
            businessMetricsMock.VerifyNoOtherCalls();
        }

        /// <remarks>
        /// The service runs in the background, so a failure while the statistics are read must not end it.
        /// </remarks>
        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void CalculateHealthAndMetricsDoesNotPropagateAFailureWhileReadingTheStatistics()
        {
            // arrange
            Mock<IApplicationConstants<CodeUnitSpecificConstants>> constantsMock = new Mock<IApplicationConstants<CodeUnitSpecificConstants>>();
            constantsMock.Setup(constants => constants.ExecutionMode).Returns(TestRun.Instance);
            Mock<IServerLog> logMock = new Mock<IServerLog>();
            logMock.Setup(log => log.Logger).Returns(new Mock<IGRYLog>().Object);
            Mock<IBusinessLogicService> businessLogicServiceMock = new Mock<IBusinessLogicService>();
            businessLogicServiceMock.Setup(service => service.GetToolCallStatistics()).Throws(new InvalidOperationException("statistics are not available"));
            Mock<IBusinessMetrics> businessMetricsMock = new Mock<IBusinessMetrics>();
            MetricsService metricsService = new MetricsService(constantsMock.Object, logMock.Object, businessLogicServiceMock.Object, businessMetricsMock.Object);

            // act
            metricsService.CalculateHealthAndMetrics();

            // assert
            businessMetricsMock.VerifyNoOtherCalls();
        }
    }
}
