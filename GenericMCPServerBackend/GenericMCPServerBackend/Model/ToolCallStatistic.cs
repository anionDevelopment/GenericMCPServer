using System;

namespace GenericMCPServerBackend.Core.Model
{
    /// <summary>
    /// How often one declared tool was called since the server started and when that happened the last time. A tool is
    /// identified by its mcp-server and its name, because a tool-name is unambiguous within its mcp-server only.
    /// </summary>
    public sealed class ToolCallStatistic
    {
        public ToolCallStatistic(string urlNamespace, string toolName, long amountOfCalls, DateTime? lastCallInUTC)
        {
            this.UrlNamespace = urlNamespace;
            this.ToolName = toolName;
            this.AmountOfCalls = amountOfCalls;
            this.LastCallInUTC = lastCallInUTC;
        }

        public string UrlNamespace { get; }

        public string ToolName { get; }

        public long AmountOfCalls { get; }

        /// <summary>
        /// The point in time of the last call, or null if the tool was not called yet.
        /// </summary>
        public DateTime? LastCallInUTC { get; }
    }
}
