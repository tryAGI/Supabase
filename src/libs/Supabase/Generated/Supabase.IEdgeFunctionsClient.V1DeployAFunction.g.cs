#nullable enable

namespace Supabase
{
    public partial interface IEdgeFunctionsClient
    {
        /// <summary>
        /// Deploy a function<br/>
        /// A new endpoint to deploy functions. It will create if function does not exist.
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="slug">
        /// Example: hello-world
        /// </param>
        /// <param name="bundleOnly">
        /// Example: false
        /// </param>
        /// <param name="forceBundle">
        /// Example: false
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.DeployFunctionResponseOutput> V1DeployAFunctionAsync(
            string @ref,

            global::Supabase.FunctionDeployBody request,
            string? slug = default,
            string? bundleOnly = default,
            string? forceBundle = default,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Deploy a function<br/>
        /// A new endpoint to deploy functions. It will create if function does not exist.
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="slug">
        /// Example: hello-world
        /// </param>
        /// <param name="bundleOnly">
        /// Example: false
        /// </param>
        /// <param name="forceBundle">
        /// Example: false
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.AutoSDKHttpResponse<global::Supabase.DeployFunctionResponseOutput>> V1DeployAFunctionAsResponseAsync(
            string @ref,

            global::Supabase.FunctionDeployBody request,
            string? slug = default,
            string? bundleOnly = default,
            string? forceBundle = default,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Deploy a function<br/>
        /// A new endpoint to deploy functions. It will create if function does not exist.
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="slug">
        /// Example: hello-world
        /// </param>
        /// <param name="bundleOnly">
        /// Example: false
        /// </param>
        /// <param name="forceBundle">
        /// Example: false
        /// </param>
        /// <param name="file"></param>
        /// <param name="metadata"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.DeployFunctionResponseOutput> V1DeployAFunctionAsync(
            string @ref,
            global::System.Collections.Generic.IList<byte[]> file,
            global::Supabase.FunctionDeployBodyMetadata metadata,
            string? slug = default,
            string? bundleOnly = default,
            string? forceBundle = default,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Deploy a function<br/>
        /// A new endpoint to deploy functions. It will create if function does not exist.
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="slug">
        /// Example: hello-world
        /// </param>
        /// <param name="bundleOnly">
        /// Example: false
        /// </param>
        /// <param name="forceBundle">
        /// Example: false
        /// </param>
        /// <param name="file">
        /// The streams to send as multipart 'file' file parts.
        /// </param>
        /// <param name="fileFileNames">
        /// Optional file names to use for the multipart 'file' file parts.
        /// </param>
        /// <param name="metadata"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.DeployFunctionResponseOutput> V1DeployAFunctionAsync(
            string @ref,
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream> file,
            global::Supabase.FunctionDeployBodyMetadata metadata,
            string? slug = default,
            string? bundleOnly = default,
            string? forceBundle = default,
            global::System.Collections.Generic.IReadOnlyList<string>? fileFileNames = default,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Deploy a function<br/>
        /// A new endpoint to deploy functions. It will create if function does not exist.
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="slug">
        /// Example: hello-world
        /// </param>
        /// <param name="bundleOnly">
        /// Example: false
        /// </param>
        /// <param name="forceBundle">
        /// Example: false
        /// </param>
        /// <param name="file">
        /// The streams to send as multipart 'file' file parts.
        /// </param>
        /// <param name="fileFileNames">
        /// Optional file names to use for the multipart 'file' file parts.
        /// </param>
        /// <param name="metadata"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.AutoSDKHttpResponse<global::Supabase.DeployFunctionResponseOutput>> V1DeployAFunctionAsResponseAsync(
            string @ref,
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream> file,
            global::Supabase.FunctionDeployBodyMetadata metadata,
            string? slug = default,
            string? bundleOnly = default,
            string? forceBundle = default,
            global::System.Collections.Generic.IReadOnlyList<string>? fileFileNames = default,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Deploy a function<br/>
        /// A new endpoint to deploy functions. It will create if function does not exist.
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="slug">
        /// Example: hello-world
        /// </param>
        /// <param name="bundleOnly">
        /// Example: false
        /// </param>
        /// <param name="forceBundle">
        /// Example: false
        /// </param>
        /// <param name="file">
        /// The memory parts to send as multipart 'file' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="fileFileNames">
        /// Optional file names to use for the multipart 'file' file parts.
        /// </param>
        /// <param name="metadata"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.DeployFunctionResponseOutput> V1DeployAFunctionAsync(
            string @ref,
            global::System.Collections.Generic.IReadOnlyList<global::System.ReadOnlyMemory<byte>> file,
            global::Supabase.FunctionDeployBodyMetadata metadata,
            string? slug = default,
            string? bundleOnly = default,
            string? forceBundle = default,
            global::System.Collections.Generic.IReadOnlyList<string>? fileFileNames = default,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Deploy a function<br/>
        /// A new endpoint to deploy functions. It will create if function does not exist.
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="slug">
        /// Example: hello-world
        /// </param>
        /// <param name="bundleOnly">
        /// Example: false
        /// </param>
        /// <param name="forceBundle">
        /// Example: false
        /// </param>
        /// <param name="file">
        /// The sequence parts to send as multipart 'file' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="fileFileNames">
        /// Optional file names to use for the multipart 'file' file parts.
        /// </param>
        /// <param name="metadata"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.DeployFunctionResponseOutput> V1DeployAFunctionAsync(
            string @ref,
            global::System.Collections.Generic.IReadOnlyList<global::System.Buffers.ReadOnlySequence<byte>> file,
            global::Supabase.FunctionDeployBodyMetadata metadata,
            string? slug = default,
            string? bundleOnly = default,
            string? forceBundle = default,
            global::System.Collections.Generic.IReadOnlyList<string>? fileFileNames = default,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}