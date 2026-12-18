#nullable enable

namespace Supabase
{
    public partial interface IAnalyticsClient
    {
        /// <summary>
        /// Gets all project's logs in a single log stream<br/>
        /// Executes an SQL or LQL query on the project's unified logs stream.<br/>
        ///   Either the `iso_timestamp_start` and `iso_timestamp_end` parameters must be provided.<br/>
        ///   If both are not provided, only the last 1 minute of logs will be queried.<br/>
        ///   The timestamp range must be no more than 24 hours and is rounded to the nearest minute. If the range is more than 24 hours, a validation error will be thrown.<br/>
        ///   Filter by the `source` column to specify specific log sources, such as edge_logs, postgres_logs, etc.<br/>
        ///   Note: SQL must be written in **ClickHouse SQL dialect**.
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.AnalyticsResponseOutput> V1PostProjectLogsAsync(
            string @ref,

            global::Supabase.V1PostProjectLogsBody request,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Gets all project's logs in a single log stream<br/>
        /// Executes an SQL or LQL query on the project's unified logs stream.<br/>
        ///   Either the `iso_timestamp_start` and `iso_timestamp_end` parameters must be provided.<br/>
        ///   If both are not provided, only the last 1 minute of logs will be queried.<br/>
        ///   The timestamp range must be no more than 24 hours and is rounded to the nearest minute. If the range is more than 24 hours, a validation error will be thrown.<br/>
        ///   Filter by the `source` column to specify specific log sources, such as edge_logs, postgres_logs, etc.<br/>
        ///   Note: SQL must be written in **ClickHouse SQL dialect**.
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.AutoSDKHttpResponse<global::Supabase.AnalyticsResponseOutput>> V1PostProjectLogsAsResponseAsync(
            string @ref,

            global::Supabase.V1PostProjectLogsBody request,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Gets all project's logs in a single log stream<br/>
        /// Executes an SQL or LQL query on the project's unified logs stream.<br/>
        ///   Either the `iso_timestamp_start` and `iso_timestamp_end` parameters must be provided.<br/>
        ///   If both are not provided, only the last 1 minute of logs will be queried.<br/>
        ///   The timestamp range must be no more than 24 hours and is rounded to the nearest minute. If the range is more than 24 hours, a validation error will be thrown.<br/>
        ///   Filter by the `source` column to specify specific log sources, such as edge_logs, postgres_logs, etc.<br/>
        ///   Note: SQL must be written in **ClickHouse SQL dialect**.
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.AnalyticsResponseOutput> V1PostProjectLogsAsync(
            string @ref,
            string? sql = default,
            string? lql = default,
            global::System.DateTime? isoTimestampStart = default,
            global::System.DateTime? isoTimestampEnd = default,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}