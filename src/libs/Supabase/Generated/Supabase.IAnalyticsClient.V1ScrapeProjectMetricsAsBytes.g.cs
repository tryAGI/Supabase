#nullable enable

namespace Supabase
{
    public partial interface IAnalyticsClient
    {
        /// <summary>
        /// Scrape a project's metrics<br/>
        /// This Prometheus scrape endpoint returns the metrics of a project in the Prometheus or OpenMetrics text format. It accepts a Management API access token.<br/>
        /// Use a scoped access token with **Logs** set to **Read only**. By default, this endpoint accepts up to 10 requests per minute for each user and project. All the scrape jobs that use your tokens for the same project share this limit, so keep the scrapes of one project at 10 requests per minute or fewer.<br/>
        /// Without `instance_id`, the response contains the metrics of the primary database. Set `instance_id` to the project ref for the primary database, or to the identifier of an active read replica of the project. Any other value returns a 404.<br/>
        /// The endpoint returns the full set of metrics on each request, so scrape once per minute.<br/>
        /// Example Prometheus scrape configuration:<br/>
        /// ```yaml<br/>
        /// scrape_configs:<br/>
        ///   - job_name: supabase<br/>
        ///     scrape_interval: 60s<br/>
        ///     scrape_timeout: 15s<br/>
        ///     scheme: https<br/>
        ///     metrics_path: /v1/projects/YOUR_PROJECT_REF/analytics/metrics<br/>
        ///     authorization:<br/>
        ///       type: Bearer<br/>
        ///       credentials: 'YOUR_ACCESS_TOKEN'<br/>
        ///     static_configs:<br/>
        ///       - targets: ['api.supabase.com:443']<br/>
        ///   # To scrape a read replica, uncomment this job:<br/>
        ///   # - job_name: supabase-read-replica<br/>
        ///   #   scrape_interval: 60s<br/>
        ///   #   scrape_timeout: 15s<br/>
        ///   #   scheme: https<br/>
        ///   #   metrics_path: /v1/projects/YOUR_PROJECT_REF/analytics/metrics<br/>
        ///   #   params:<br/>
        ///   #     instance_id: ['YOUR_READ_REPLICA_ID']<br/>
        ///   #   authorization:<br/>
        ///   #     type: Bearer<br/>
        ///   #     credentials: 'YOUR_ACCESS_TOKEN'<br/>
        ///   #   static_configs:<br/>
        ///   #     - targets: ['api.supabase.com:443']<br/>
        /// ```<br/>
        /// Replace `YOUR_PROJECT_REF` with your project ref, and `YOUR_ACCESS_TOKEN` with your token.<br/>
        /// The request to the project times out after 10 seconds, so set `scrape_timeout` to more than 10 seconds.<br/>
        /// To scrape a read replica, uncomment the `supabase-read-replica` job and replace `YOUR_READ_REPLICA_ID` with the identifier of the read replica. The job sends it as the `instance_id` query parameter.<br/>
        /// For setup guides and dashboards, see the [Metrics API documentation](https://supabase.com/docs/guides/observability/metrics).
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="instanceId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> V1ScrapeProjectMetricsAsBytesAsync(
            string @ref,
            string? instanceId = default,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Scrape a project's metrics<br/>
        /// This Prometheus scrape endpoint returns the metrics of a project in the Prometheus or OpenMetrics text format. It accepts a Management API access token.<br/>
        /// Use a scoped access token with **Logs** set to **Read only**. By default, this endpoint accepts up to 10 requests per minute for each user and project. All the scrape jobs that use your tokens for the same project share this limit, so keep the scrapes of one project at 10 requests per minute or fewer.<br/>
        /// Without `instance_id`, the response contains the metrics of the primary database. Set `instance_id` to the project ref for the primary database, or to the identifier of an active read replica of the project. Any other value returns a 404.<br/>
        /// The endpoint returns the full set of metrics on each request, so scrape once per minute.<br/>
        /// Example Prometheus scrape configuration:<br/>
        /// ```yaml<br/>
        /// scrape_configs:<br/>
        ///   - job_name: supabase<br/>
        ///     scrape_interval: 60s<br/>
        ///     scrape_timeout: 15s<br/>
        ///     scheme: https<br/>
        ///     metrics_path: /v1/projects/YOUR_PROJECT_REF/analytics/metrics<br/>
        ///     authorization:<br/>
        ///       type: Bearer<br/>
        ///       credentials: 'YOUR_ACCESS_TOKEN'<br/>
        ///     static_configs:<br/>
        ///       - targets: ['api.supabase.com:443']<br/>
        ///   # To scrape a read replica, uncomment this job:<br/>
        ///   # - job_name: supabase-read-replica<br/>
        ///   #   scrape_interval: 60s<br/>
        ///   #   scrape_timeout: 15s<br/>
        ///   #   scheme: https<br/>
        ///   #   metrics_path: /v1/projects/YOUR_PROJECT_REF/analytics/metrics<br/>
        ///   #   params:<br/>
        ///   #     instance_id: ['YOUR_READ_REPLICA_ID']<br/>
        ///   #   authorization:<br/>
        ///   #     type: Bearer<br/>
        ///   #     credentials: 'YOUR_ACCESS_TOKEN'<br/>
        ///   #   static_configs:<br/>
        ///   #     - targets: ['api.supabase.com:443']<br/>
        /// ```<br/>
        /// Replace `YOUR_PROJECT_REF` with your project ref, and `YOUR_ACCESS_TOKEN` with your token.<br/>
        /// The request to the project times out after 10 seconds, so set `scrape_timeout` to more than 10 seconds.<br/>
        /// To scrape a read replica, uncomment the `supabase-read-replica` job and replace `YOUR_READ_REPLICA_ID` with the identifier of the read replica. The job sends it as the `instance_id` query parameter.<br/>
        /// For setup guides and dashboards, see the [Metrics API documentation](https://supabase.com/docs/guides/observability/metrics).
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="instanceId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> V1ScrapeProjectMetricsAsBytesAsStreamAsync(
            string @ref,
            string? instanceId = default,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Scrape a project's metrics<br/>
        /// This Prometheus scrape endpoint returns the metrics of a project in the Prometheus or OpenMetrics text format. It accepts a Management API access token.<br/>
        /// Use a scoped access token with **Logs** set to **Read only**. By default, this endpoint accepts up to 10 requests per minute for each user and project. All the scrape jobs that use your tokens for the same project share this limit, so keep the scrapes of one project at 10 requests per minute or fewer.<br/>
        /// Without `instance_id`, the response contains the metrics of the primary database. Set `instance_id` to the project ref for the primary database, or to the identifier of an active read replica of the project. Any other value returns a 404.<br/>
        /// The endpoint returns the full set of metrics on each request, so scrape once per minute.<br/>
        /// Example Prometheus scrape configuration:<br/>
        /// ```yaml<br/>
        /// scrape_configs:<br/>
        ///   - job_name: supabase<br/>
        ///     scrape_interval: 60s<br/>
        ///     scrape_timeout: 15s<br/>
        ///     scheme: https<br/>
        ///     metrics_path: /v1/projects/YOUR_PROJECT_REF/analytics/metrics<br/>
        ///     authorization:<br/>
        ///       type: Bearer<br/>
        ///       credentials: 'YOUR_ACCESS_TOKEN'<br/>
        ///     static_configs:<br/>
        ///       - targets: ['api.supabase.com:443']<br/>
        ///   # To scrape a read replica, uncomment this job:<br/>
        ///   # - job_name: supabase-read-replica<br/>
        ///   #   scrape_interval: 60s<br/>
        ///   #   scrape_timeout: 15s<br/>
        ///   #   scheme: https<br/>
        ///   #   metrics_path: /v1/projects/YOUR_PROJECT_REF/analytics/metrics<br/>
        ///   #   params:<br/>
        ///   #     instance_id: ['YOUR_READ_REPLICA_ID']<br/>
        ///   #   authorization:<br/>
        ///   #     type: Bearer<br/>
        ///   #     credentials: 'YOUR_ACCESS_TOKEN'<br/>
        ///   #   static_configs:<br/>
        ///   #     - targets: ['api.supabase.com:443']<br/>
        /// ```<br/>
        /// Replace `YOUR_PROJECT_REF` with your project ref, and `YOUR_ACCESS_TOKEN` with your token.<br/>
        /// The request to the project times out after 10 seconds, so set `scrape_timeout` to more than 10 seconds.<br/>
        /// To scrape a read replica, uncomment the `supabase-read-replica` job and replace `YOUR_READ_REPLICA_ID` with the identifier of the read replica. The job sends it as the `instance_id` query parameter.<br/>
        /// For setup guides and dashboards, see the [Metrics API documentation](https://supabase.com/docs/guides/observability/metrics).
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="instanceId"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.AutoSDKHttpResponse<global::System.IO.Stream>> V1ScrapeProjectMetricsAsBytesAsStreamAsResponseAsync(
            string @ref,
            string? instanceId = default,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Scrape a project's metrics<br/>
        /// This Prometheus scrape endpoint returns the metrics of a project in the Prometheus or OpenMetrics text format. It accepts a Management API access token.<br/>
        /// Use a scoped access token with **Logs** set to **Read only**. By default, this endpoint accepts up to 10 requests per minute for each user and project. All the scrape jobs that use your tokens for the same project share this limit, so keep the scrapes of one project at 10 requests per minute or fewer.<br/>
        /// Without `instance_id`, the response contains the metrics of the primary database. Set `instance_id` to the project ref for the primary database, or to the identifier of an active read replica of the project. Any other value returns a 404.<br/>
        /// The endpoint returns the full set of metrics on each request, so scrape once per minute.<br/>
        /// Example Prometheus scrape configuration:<br/>
        /// ```yaml<br/>
        /// scrape_configs:<br/>
        ///   - job_name: supabase<br/>
        ///     scrape_interval: 60s<br/>
        ///     scrape_timeout: 15s<br/>
        ///     scheme: https<br/>
        ///     metrics_path: /v1/projects/YOUR_PROJECT_REF/analytics/metrics<br/>
        ///     authorization:<br/>
        ///       type: Bearer<br/>
        ///       credentials: 'YOUR_ACCESS_TOKEN'<br/>
        ///     static_configs:<br/>
        ///       - targets: ['api.supabase.com:443']<br/>
        ///   # To scrape a read replica, uncomment this job:<br/>
        ///   # - job_name: supabase-read-replica<br/>
        ///   #   scrape_interval: 60s<br/>
        ///   #   scrape_timeout: 15s<br/>
        ///   #   scheme: https<br/>
        ///   #   metrics_path: /v1/projects/YOUR_PROJECT_REF/analytics/metrics<br/>
        ///   #   params:<br/>
        ///   #     instance_id: ['YOUR_READ_REPLICA_ID']<br/>
        ///   #   authorization:<br/>
        ///   #     type: Bearer<br/>
        ///   #     credentials: 'YOUR_ACCESS_TOKEN'<br/>
        ///   #   static_configs:<br/>
        ///   #     - targets: ['api.supabase.com:443']<br/>
        /// ```<br/>
        /// Replace `YOUR_PROJECT_REF` with your project ref, and `YOUR_ACCESS_TOKEN` with your token.<br/>
        /// The request to the project times out after 10 seconds, so set `scrape_timeout` to more than 10 seconds.<br/>
        /// To scrape a read replica, uncomment the `supabase-read-replica` job and replace `YOUR_READ_REPLICA_ID` with the identifier of the read replica. The job sends it as the `instance_id` query parameter.<br/>
        /// For setup guides and dashboards, see the [Metrics API documentation](https://supabase.com/docs/guides/observability/metrics).
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="instanceId"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::Supabase.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> V1ScrapeProjectMetricsAsBytesWriteToAsync(
            string @ref,
            global::System.Buffers.IBufferWriter<byte> destination,
            string? instanceId = default,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Scrape a project's metrics<br/>
        /// This Prometheus scrape endpoint returns the metrics of a project in the Prometheus or OpenMetrics text format. It accepts a Management API access token.<br/>
        /// Use a scoped access token with **Logs** set to **Read only**. By default, this endpoint accepts up to 10 requests per minute for each user and project. All the scrape jobs that use your tokens for the same project share this limit, so keep the scrapes of one project at 10 requests per minute or fewer.<br/>
        /// Without `instance_id`, the response contains the metrics of the primary database. Set `instance_id` to the project ref for the primary database, or to the identifier of an active read replica of the project. Any other value returns a 404.<br/>
        /// The endpoint returns the full set of metrics on each request, so scrape once per minute.<br/>
        /// Example Prometheus scrape configuration:<br/>
        /// ```yaml<br/>
        /// scrape_configs:<br/>
        ///   - job_name: supabase<br/>
        ///     scrape_interval: 60s<br/>
        ///     scrape_timeout: 15s<br/>
        ///     scheme: https<br/>
        ///     metrics_path: /v1/projects/YOUR_PROJECT_REF/analytics/metrics<br/>
        ///     authorization:<br/>
        ///       type: Bearer<br/>
        ///       credentials: 'YOUR_ACCESS_TOKEN'<br/>
        ///     static_configs:<br/>
        ///       - targets: ['api.supabase.com:443']<br/>
        ///   # To scrape a read replica, uncomment this job:<br/>
        ///   # - job_name: supabase-read-replica<br/>
        ///   #   scrape_interval: 60s<br/>
        ///   #   scrape_timeout: 15s<br/>
        ///   #   scheme: https<br/>
        ///   #   metrics_path: /v1/projects/YOUR_PROJECT_REF/analytics/metrics<br/>
        ///   #   params:<br/>
        ///   #     instance_id: ['YOUR_READ_REPLICA_ID']<br/>
        ///   #   authorization:<br/>
        ///   #     type: Bearer<br/>
        ///   #     credentials: 'YOUR_ACCESS_TOKEN'<br/>
        ///   #   static_configs:<br/>
        ///   #     - targets: ['api.supabase.com:443']<br/>
        /// ```<br/>
        /// Replace `YOUR_PROJECT_REF` with your project ref, and `YOUR_ACCESS_TOKEN` with your token.<br/>
        /// The request to the project times out after 10 seconds, so set `scrape_timeout` to more than 10 seconds.<br/>
        /// To scrape a read replica, uncomment the `supabase-read-replica` job and replace `YOUR_READ_REPLICA_ID` with the identifier of the read replica. The job sends it as the `instance_id` query parameter.<br/>
        /// For setup guides and dashboards, see the [Metrics API documentation](https://supabase.com/docs/guides/observability/metrics).
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="instanceId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.AutoSDKHttpResponse<byte[]>> V1ScrapeProjectMetricsAsBytesAsResponseAsync(
            string @ref,
            string? instanceId = default,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}