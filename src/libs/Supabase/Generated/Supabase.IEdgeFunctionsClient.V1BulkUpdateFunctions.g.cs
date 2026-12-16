#nullable enable

namespace Supabase
{
    public partial interface IEdgeFunctionsClient
    {
        /// <summary>
        /// Bulk update functions<br/>
        /// Bulk update functions. It will create a new function or replace existing. The operation is idempotent. NOTE: You will need to manually bump the version. If you set a version that wasn't deployed, your function can fail with a `NOT_FOUND_FUNCTION_BLOB` error. See the [error codes](https://supabase.com/docs/guides/functions/error-codes#notfoundfunctionblob) for details.
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.BulkUpdateFunctionResponseOutput> V1BulkUpdateFunctionsAsync(
            string @ref,

            global::System.Collections.Generic.IList<global::Supabase.BulkUpdateFunctionBodyItem> request,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Bulk update functions<br/>
        /// Bulk update functions. It will create a new function or replace existing. The operation is idempotent. NOTE: You will need to manually bump the version. If you set a version that wasn't deployed, your function can fail with a `NOT_FOUND_FUNCTION_BLOB` error. See the [error codes](https://supabase.com/docs/guides/functions/error-codes#notfoundfunctionblob) for details.
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.AutoSDKHttpResponse<global::Supabase.BulkUpdateFunctionResponseOutput>> V1BulkUpdateFunctionsAsResponseAsync(
            string @ref,

            global::System.Collections.Generic.IList<global::Supabase.BulkUpdateFunctionBodyItem> request,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}