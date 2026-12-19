using GenericMCPServerBackend.Core.Constants;
using GenericMCPServerBackend.Core.Model;
using GenericMCPServerBackend.Core.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Prometheus;
using System;

namespace GenericMCPServerBackend.Tests.Testcases.Services
{
    [TestClass]
    public class BusinessMetricsTests
    {
        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void SetToolCallStatisticSetsTheGaugesOfThatToolOnly()
        {
            // arrange
            BusinessMetrics businessMetrics = new BusinessMetrics();
            // prometheus-net returns the already registered gauge when it is created again with the same configuration.
            Gauge toolCalls = Metrics.CreateGauge(CodeUnitSpecificConstants.MetricsNameToolCalls, "Amount of calls of a declared tool since the server started.", CodeUnitSpecificConstants.MetricsLabelMCPServer, CodeUnitSpecificConstants.MetricsLabelToolName);
            Gauge toolLastCall = Metrics.CreateGauge(CodeUnitSpecificConstants.MetricsNameToolLastCall, "Point in time of the last call of a declared tool as unix-timestamp in seconds. A tool which was not called yet has no value.", CodeUnitSpecificConstants.MetricsLabelMCPServer, CodeUnitSpecificConstants.MetricsLabelToolName);
            double callsOfTheSameToolInAnotherMCPServerBefore = toolCalls.WithLabels("BusinessMetricsTestsOtherServer", "BusinessMetricsTestsTool").Value;

            // act
            businessMetrics.SetToolCallStatistic(new ToolCallStatistic("BusinessMetricsTestsServer", "BusinessMetricsTestsTool", 7, new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc)));

            // assert
            Assert.AreEqual(7, toolCalls.WithLabels("BusinessMetricsTestsServer", "BusinessMetricsTestsTool").Value);
            Assert.AreEqual(1767323045, toolLastCall.WithLabels("BusinessMetricsTestsServer", "BusinessMetricsTestsTool").Value);
            Assert.AreEqual(callsOfTheSameToolInAnotherMCPServerBefore, toolCalls.WithLabels("BusinessMetricsTestsOtherServer", "BusinessMetricsTestsTool").Value);
        }
    }
}
