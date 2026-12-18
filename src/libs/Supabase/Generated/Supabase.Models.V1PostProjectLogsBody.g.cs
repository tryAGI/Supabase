
#nullable enable

namespace Supabase
{
    /// <summary>
    /// Request body for searching project logs with POST body<br/>
    /// Example: {"sql":"select event_message from edge_logs limit 10","iso_timestamp_start":"2025-03-01T00:00:00Z","iso_timestamp_end":"2025-03-01T23:59:59Z"}
    /// </summary>
    public sealed partial class V1PostProjectLogsBody
    {
        /// <summary>
        /// Custom SQL query to execute on the logs. See [querying logs](https://supabase.com/docs/guides/monitoring-and-debugging/logs#querying-with-the-logs-explorer) for more details.<br/>
        /// Example: select event_message from edge_logs limit 10
        /// </summary>
        /// <example>select event_message from edge_logs limit 10</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sql")]
        public string? Sql { get; set; }

        /// <summary>
        /// Custom LQL query to execute on the logs. See [querying logs](https://supabase.com/docs/guides/monitoring-and-debugging/logs#querying-with-the-logs-explorer) for more details.<br/>
        /// Example: s:event_message
        /// </summary>
        /// <example>s:event_message</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("lql")]
        public string? Lql { get; set; }

        /// <summary>
        /// Example: 2025-03-01T00:00:00Z
        /// </summary>
        /// <example>2025-03-01T00:00:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("iso_timestamp_start")]
        public global::System.DateTime? IsoTimestampStart { get; set; }

        /// <summary>
        /// Example: 2025-03-01T23:59:59Z
        /// </summary>
        /// <example>2025-03-01T23:59:59Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("iso_timestamp_end")]
        public global::System.DateTime? IsoTimestampEnd { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="V1PostProjectLogsBody" /> class.
        /// </summary>
        /// <param name="sql">
        /// Custom SQL query to execute on the logs. See [querying logs](https://supabase.com/docs/guides/monitoring-and-debugging/logs#querying-with-the-logs-explorer) for more details.<br/>
        /// Example: select event_message from edge_logs limit 10
        /// </param>
        /// <param name="lql">
        /// Custom LQL query to execute on the logs. See [querying logs](https://supabase.com/docs/guides/monitoring-and-debugging/logs#querying-with-the-logs-explorer) for more details.<br/>
        /// Example: s:event_message
        /// </param>
        /// <param name="isoTimestampStart">
        /// Example: 2025-03-01T00:00:00Z
        /// </param>
        /// <param name="isoTimestampEnd">
        /// Example: 2025-03-01T23:59:59Z
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public V1PostProjectLogsBody(
            string? sql,
            string? lql,
            global::System.DateTime? isoTimestampStart,
            global::System.DateTime? isoTimestampEnd)
        {
            this.Sql = sql;
            this.Lql = lql;
            this.IsoTimestampStart = isoTimestampStart;
            this.IsoTimestampEnd = isoTimestampEnd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="V1PostProjectLogsBody" /> class.
        /// </summary>
        public V1PostProjectLogsBody()
        {
        }

    }
}