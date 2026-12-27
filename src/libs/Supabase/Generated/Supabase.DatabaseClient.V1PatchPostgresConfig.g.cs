
#nullable enable

namespace Supabase
{
    public partial class DatabaseClient
    {


        private static readonly global::Supabase.EndPointSecurityRequirement s_V1PatchPostgresConfigSecurityRequirement0 =
            new global::Supabase.EndPointSecurityRequirement
            {
                Authorizations = new global::Supabase.EndPointAuthorizationRequirement[]
                {                    new global::Supabase.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "HttpBearer",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::Supabase.EndPointSecurityRequirement[] s_V1PatchPostgresConfigSecurityRequirements =
            new global::Supabase.EndPointSecurityRequirement[]
            {                s_V1PatchPostgresConfigSecurityRequirement0,
            };
        partial void PrepareV1PatchPostgresConfigArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string @ref,
            global::Supabase.UpdatePostgresConfigBody request);
        partial void PrepareV1PatchPostgresConfigRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string @ref,
            global::Supabase.UpdatePostgresConfigBody request);
        partial void ProcessV1PatchPostgresConfigResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessV1PatchPostgresConfigResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Partially updates project's Postgres config
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Supabase.PostgresConfigResponseOutput> V1PatchPostgresConfigAsync(
            string @ref,

            global::Supabase.UpdatePostgresConfigBody request,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await V1PatchPostgresConfigAsResponseAsync(
                @ref: @ref,

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Partially updates project's Postgres config
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Supabase.AutoSDKHttpResponse<global::Supabase.PostgresConfigResponseOutput>> V1PatchPostgresConfigAsResponseAsync(
            string @ref,

            global::Supabase.UpdatePostgresConfigBody request,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareV1PatchPostgresConfigArguments(
                httpClient: HttpClient,
                @ref: ref @ref,
                request: request);


            var __authorizations = global::Supabase.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_V1PatchPostgresConfigSecurityRequirements,
                operationName: "V1PatchPostgresConfigAsync");

            using var __timeoutCancellationTokenSource = global::Supabase.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::Supabase.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::Supabase.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::Supabase.PathBuilder(
                                path: $"/v1/projects/{@ref}/config/database/postgres",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::Supabase.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: new global::System.Net.Http.HttpMethod("PATCH"),
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }
                            var __httpRequestContentBody = request.ToJson(JsonSerializerContext);
                            var __httpRequestContent = new global::System.Net.Http.StringContent(
                                content: __httpRequestContentBody,
                                encoding: global::System.Text.Encoding.UTF8,
                                mediaType: "application/json");
                            __httpRequest.Content = __httpRequestContent;
                global::Supabase.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareV1PatchPostgresConfigRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    @ref: @ref,
                    request: request);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::Supabase.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::Supabase.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "V1PatchPostgresConfig",
                                methodName: "V1PatchPostgresConfigAsync",
                                pathTemplate: "$\"/v1/projects/{@ref}/config/database/postgres\"",
                                httpMethod: "PATCH",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::Supabase.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::Supabase.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::Supabase.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Supabase.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "V1PatchPostgresConfig",
                                methodName: "V1PatchPostgresConfigAsync",
                                pathTemplate: "$\"/v1/projects/{@ref}/config/database/postgres\"",
                                httpMethod: "PATCH",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::Supabase.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::Supabase.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::Supabase.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::Supabase.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::Supabase.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Supabase.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "V1PatchPostgresConfig",
                                methodName: "V1PatchPostgresConfigAsync",
                                pathTemplate: "$\"/v1/projects/{@ref}/config/database/postgres\"",
                                httpMethod: "PATCH",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::Supabase.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessV1PatchPostgresConfigResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Supabase.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Supabase.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "V1PatchPostgresConfig",
                                methodName: "V1PatchPostgresConfigAsync",
                                pathTemplate: "$\"/v1/projects/{@ref}/config/database/postgres\"",
                                httpMethod: "PATCH",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::Supabase.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Supabase.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "V1PatchPostgresConfig",
                                methodName: "V1PatchPostgresConfigAsync",
                                pathTemplate: "$\"/v1/projects/{@ref}/config/database/postgres\"",
                                httpMethod: "PATCH",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            //
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::Supabase.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_401 is { Length: > 0 } ? __content_401 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_401,
                                    responseBody: __content_401,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            //
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::Supabase.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_403 is { Length: > 0 } ? __content_403 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_403,
                                    responseBody: __content_403,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            //
                            if ((int)__response.StatusCode == 429)
                            {
                                string? __content_429 = null;
                                global::System.Exception? __exception_429 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_429 = __ex;
                                }


                                throw global::Supabase.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_429 is { Length: > 0 } ? __content_429 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_429,
                                    responseBody: __content_429,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            //
                            if ((int)__response.StatusCode == 500)
                            {
                                string? __content_500 = null;
                                global::System.Exception? __exception_500 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_500 = __ex;
                                }


                                throw global::Supabase.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_500 is { Length: > 0 } ? __content_500 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_500,
                                    responseBody: __content_500,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessV1PatchPostgresConfigResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::Supabase.PostgresConfigResponseOutput.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::Supabase.AutoSDKHttpResponse<global::Supabase.PostgresConfigResponseOutput>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Supabase.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::Supabase.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::Supabase.PostgresConfigResponseOutput.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::Supabase.AutoSDKHttpResponse<global::Supabase.PostgresConfigResponseOutput>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Supabase.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::Supabase.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// Partially updates project's Postgres config
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="effectiveCacheSize"></param>
        /// <param name="logicalDecodingWorkMem"></param>
        /// <param name="pgStatStatementsMax"></param>
        /// <param name="pgNetBatchSize"></param>
        /// <param name="autovacuumMaxWorkers"></param>
        /// <param name="autovacuumWorkMem"></param>
        /// <param name="cronLogStatement"></param>
        /// <param name="logAutovacuumMinDuration">
        /// Default unit: ms
        /// </param>
        /// <param name="logCheckpoints"></param>
        /// <param name="logConnections"></param>
        /// <param name="logDisconnections"></param>
        /// <param name="logDuration"></param>
        /// <param name="logLockWaits"></param>
        /// <param name="logRecoveryConflictWaits"></param>
        /// <param name="logReplicationCommands"></param>
        /// <param name="logStartupProgressInterval">
        /// Default unit: ms
        /// </param>
        /// <param name="logTempFiles"></param>
        /// <param name="maintenanceWorkMem"></param>
        /// <param name="trackActivityQuerySize"></param>
        /// <param name="maxConnections"></param>
        /// <param name="maxLocksPerTransaction"></param>
        /// <param name="maxLogicalReplicationWorkers"></param>
        /// <param name="maxParallelMaintenanceWorkers"></param>
        /// <param name="maxParallelWorkers"></param>
        /// <param name="maxParallelWorkersPerGather"></param>
        /// <param name="maxReplicationSlots"></param>
        /// <param name="maxSlotWalKeepSize"></param>
        /// <param name="maxStandbyArchiveDelay"></param>
        /// <param name="maxStandbyStreamingDelay"></param>
        /// <param name="maxSyncWorkersPerSubscription"></param>
        /// <param name="maxWalSize"></param>
        /// <param name="maxWalSenders"></param>
        /// <param name="maxWorkerProcesses"></param>
        /// <param name="sessionReplicationRole"></param>
        /// <param name="sharedBuffers"></param>
        /// <param name="statementTimeout">
        /// Default unit: ms
        /// </param>
        /// <param name="trackCommitTimestamp"></param>
        /// <param name="walKeepSize"></param>
        /// <param name="walSenderTimeout">
        /// Default unit: ms
        /// </param>
        /// <param name="workMem"></param>
        /// <param name="checkpointTimeout">
        /// Default unit: s
        /// </param>
        /// <param name="hotStandbyFeedback"></param>
        /// <param name="restartDatabase"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::Supabase.PostgresConfigResponseOutput> V1PatchPostgresConfigAsync(
            string @ref,
            string? effectiveCacheSize = default,
            string? logicalDecodingWorkMem = default,
            int? pgStatStatementsMax = default,
            int? pgNetBatchSize = default,
            int? autovacuumMaxWorkers = default,
            string? autovacuumWorkMem = default,
            bool? cronLogStatement = default,
            string? logAutovacuumMinDuration = default,
            bool? logCheckpoints = default,
            bool? logConnections = default,
            bool? logDisconnections = default,
            bool? logDuration = default,
            bool? logLockWaits = default,
            bool? logRecoveryConflictWaits = default,
            bool? logReplicationCommands = default,
            string? logStartupProgressInterval = default,
            string? logTempFiles = default,
            string? maintenanceWorkMem = default,
            string? trackActivityQuerySize = default,
            int? maxConnections = default,
            int? maxLocksPerTransaction = default,
            int? maxLogicalReplicationWorkers = default,
            int? maxParallelMaintenanceWorkers = default,
            int? maxParallelWorkers = default,
            int? maxParallelWorkersPerGather = default,
            long? maxReplicationSlots = default,
            string? maxSlotWalKeepSize = default,
            string? maxStandbyArchiveDelay = default,
            string? maxStandbyStreamingDelay = default,
            int? maxSyncWorkersPerSubscription = default,
            string? maxWalSize = default,
            long? maxWalSenders = default,
            int? maxWorkerProcesses = default,
            global::Supabase.UpdatePostgresConfigBodySessionReplicationRole? sessionReplicationRole = default,
            string? sharedBuffers = default,
            string? statementTimeout = default,
            bool? trackCommitTimestamp = default,
            string? walKeepSize = default,
            string? walSenderTimeout = default,
            string? workMem = default,
            string? checkpointTimeout = default,
            bool? hotStandbyFeedback = default,
            bool? restartDatabase = default,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::Supabase.UpdatePostgresConfigBody
            {
                EffectiveCacheSize = effectiveCacheSize,
                LogicalDecodingWorkMem = logicalDecodingWorkMem,
                PgStatStatementsMax = pgStatStatementsMax,
                PgNetBatchSize = pgNetBatchSize,
                AutovacuumMaxWorkers = autovacuumMaxWorkers,
                AutovacuumWorkMem = autovacuumWorkMem,
                CronLogStatement = cronLogStatement,
                LogAutovacuumMinDuration = logAutovacuumMinDuration,
                LogCheckpoints = logCheckpoints,
                LogConnections = logConnections,
                LogDisconnections = logDisconnections,
                LogDuration = logDuration,
                LogLockWaits = logLockWaits,
                LogRecoveryConflictWaits = logRecoveryConflictWaits,
                LogReplicationCommands = logReplicationCommands,
                LogStartupProgressInterval = logStartupProgressInterval,
                LogTempFiles = logTempFiles,
                MaintenanceWorkMem = maintenanceWorkMem,
                TrackActivityQuerySize = trackActivityQuerySize,
                MaxConnections = maxConnections,
                MaxLocksPerTransaction = maxLocksPerTransaction,
                MaxLogicalReplicationWorkers = maxLogicalReplicationWorkers,
                MaxParallelMaintenanceWorkers = maxParallelMaintenanceWorkers,
                MaxParallelWorkers = maxParallelWorkers,
                MaxParallelWorkersPerGather = maxParallelWorkersPerGather,
                MaxReplicationSlots = maxReplicationSlots,
                MaxSlotWalKeepSize = maxSlotWalKeepSize,
                MaxStandbyArchiveDelay = maxStandbyArchiveDelay,
                MaxStandbyStreamingDelay = maxStandbyStreamingDelay,
                MaxSyncWorkersPerSubscription = maxSyncWorkersPerSubscription,
                MaxWalSize = maxWalSize,
                MaxWalSenders = maxWalSenders,
                MaxWorkerProcesses = maxWorkerProcesses,
                SessionReplicationRole = sessionReplicationRole,
                SharedBuffers = sharedBuffers,
                StatementTimeout = statementTimeout,
                TrackCommitTimestamp = trackCommitTimestamp,
                WalKeepSize = walKeepSize,
                WalSenderTimeout = walSenderTimeout,
                WorkMem = workMem,
                CheckpointTimeout = checkpointTimeout,
                HotStandbyFeedback = hotStandbyFeedback,
                RestartDatabase = restartDatabase,
            };

            return await V1PatchPostgresConfigAsync(
                @ref: @ref,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}