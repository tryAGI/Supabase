
#nullable enable

namespace Supabase
{
    public partial class OAuthClient
    {


        private static readonly global::Supabase.EndPointSecurityRequirement s_V1AuthorizeUserSecurityRequirement0 =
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
        private static readonly global::Supabase.EndPointSecurityRequirement[] s_V1AuthorizeUserSecurityRequirements =
            new global::Supabase.EndPointSecurityRequirement[]
            {                s_V1AuthorizeUserSecurityRequirement0,
            };
        partial void PrepareV1AuthorizeUserArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref global::System.Guid clientId,
            ref global::Supabase.V1AuthorizeUserResponseType responseType,
            ref string redirectUri,
            ref string? scope,
            ref string? state,
            ref string? responseMode,
            ref string? codeChallenge,
            ref global::Supabase.V1AuthorizeUserCodeChallengeMethod? codeChallengeMethod,
            ref string? organizationSlug,
            ref string? projectRef,
            ref global::Supabase.V1AuthorizeUserTargetFlow? targetFlow,
            ref global::Supabase.V1AuthorizeUserIdpHint? idpHint,
            ref string? resource);
        partial void PrepareV1AuthorizeUserRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            global::System.Guid clientId,
            global::Supabase.V1AuthorizeUserResponseType responseType,
            string redirectUri,
            string? scope,
            string? state,
            string? responseMode,
            string? codeChallenge,
            global::Supabase.V1AuthorizeUserCodeChallengeMethod? codeChallengeMethod,
            string? organizationSlug,
            string? projectRef,
            global::Supabase.V1AuthorizeUserTargetFlow? targetFlow,
            global::Supabase.V1AuthorizeUserIdpHint? idpHint,
            string? resource);
        partial void ProcessV1AuthorizeUserResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        /// <summary>
        /// Authorize user through oauth<br/>
        /// This is an **experimental** endpoint. It is subject to change or removal in future versions. Use it with caution, as it may not remain supported or stable.<br/>
        /// This endpoint is currently in its **Beta** stage.
        /// </summary>
        /// <param name="clientId">
        /// Example: 66666666-6666-4666-8666-666666666666
        /// </param>
        /// <param name="responseType">
        /// Example: code
        /// </param>
        /// <param name="redirectUri">
        /// Example: https://app.acme.com/auth/callback
        /// </param>
        /// <param name="scope">
        /// Example: projects:read projects:write
        /// </param>
        /// <param name="state">
        /// Example: st_9f4d3a206b2e4a7e8c91
        /// </param>
        /// <param name="responseMode">
        /// Example: query
        /// </param>
        /// <param name="codeChallenge">
        /// Example: Z_P4EKbGwIkA01e3Y5fp4tMCvn_Ae5nUw7qY7XwkTrQ
        /// </param>
        /// <param name="codeChallengeMethod">
        /// Example: S256
        /// </param>
        /// <param name="organizationSlug">
        /// Example: tsrqponmlkjihgfedcba
        /// </param>
        /// <param name="projectRef">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="targetFlow"></param>
        /// <param name="idpHint"></param>
        /// <param name="resource">
        /// Example: https://mcp.supabase.com/projects
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        public async global::System.Threading.Tasks.Task V1AuthorizeUserAsync(
            global::System.Guid clientId,
            global::Supabase.V1AuthorizeUserResponseType responseType,
            string redirectUri,
            string? scope = default,
            string? state = default,
            string? responseMode = default,
            string? codeChallenge = default,
            global::Supabase.V1AuthorizeUserCodeChallengeMethod? codeChallengeMethod = default,
            string? organizationSlug = default,
            string? projectRef = default,
            global::Supabase.V1AuthorizeUserTargetFlow? targetFlow = default,
            global::Supabase.V1AuthorizeUserIdpHint? idpHint = default,
            string? resource = default,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            await V1AuthorizeUserAsResponseAsync(
                clientId: clientId,
                responseType: responseType,
                redirectUri: redirectUri,
                scope: scope,
                state: state,
                responseMode: responseMode,
                codeChallenge: codeChallenge,
                codeChallengeMethod: codeChallengeMethod,
                organizationSlug: organizationSlug,
                projectRef: projectRef,
                targetFlow: targetFlow,
                idpHint: idpHint,
                resource: resource,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);
        }
        /// <summary>
        /// Authorize user through oauth<br/>
        /// This is an **experimental** endpoint. It is subject to change or removal in future versions. Use it with caution, as it may not remain supported or stable.<br/>
        /// This endpoint is currently in its **Beta** stage.
        /// </summary>
        /// <param name="clientId">
        /// Example: 66666666-6666-4666-8666-666666666666
        /// </param>
        /// <param name="responseType">
        /// Example: code
        /// </param>
        /// <param name="redirectUri">
        /// Example: https://app.acme.com/auth/callback
        /// </param>
        /// <param name="scope">
        /// Example: projects:read projects:write
        /// </param>
        /// <param name="state">
        /// Example: st_9f4d3a206b2e4a7e8c91
        /// </param>
        /// <param name="responseMode">
        /// Example: query
        /// </param>
        /// <param name="codeChallenge">
        /// Example: Z_P4EKbGwIkA01e3Y5fp4tMCvn_Ae5nUw7qY7XwkTrQ
        /// </param>
        /// <param name="codeChallengeMethod">
        /// Example: S256
        /// </param>
        /// <param name="organizationSlug">
        /// Example: tsrqponmlkjihgfedcba
        /// </param>
        /// <param name="projectRef">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="targetFlow"></param>
        /// <param name="idpHint"></param>
        /// <param name="resource">
        /// Example: https://mcp.supabase.com/projects
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::Supabase.AutoSDKHttpResponse> V1AuthorizeUserAsResponseAsync(
            global::System.Guid clientId,
            global::Supabase.V1AuthorizeUserResponseType responseType,
            string redirectUri,
            string? scope = default,
            string? state = default,
            string? responseMode = default,
            string? codeChallenge = default,
            global::Supabase.V1AuthorizeUserCodeChallengeMethod? codeChallengeMethod = default,
            string? organizationSlug = default,
            string? projectRef = default,
            global::Supabase.V1AuthorizeUserTargetFlow? targetFlow = default,
            global::Supabase.V1AuthorizeUserIdpHint? idpHint = default,
            string? resource = default,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareV1AuthorizeUserArguments(
                httpClient: HttpClient,
                clientId: ref clientId,
                responseType: ref responseType,
                redirectUri: ref redirectUri,
                scope: ref scope,
                state: ref state,
                responseMode: ref responseMode,
                codeChallenge: ref codeChallenge,
                codeChallengeMethod: ref codeChallengeMethod,
                organizationSlug: ref organizationSlug,
                projectRef: ref projectRef,
                targetFlow: ref targetFlow,
                idpHint: ref idpHint,
                resource: ref resource);


            var __authorizations = global::Supabase.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_V1AuthorizeUserSecurityRequirements,
                operationName: "V1AuthorizeUserAsync");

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
                                path: "/v1/oauth/authorize",
                                baseUri: HttpClient.BaseAddress);
                            __pathBuilder
                                .AddRequiredParameter("client_id", clientId.ToString() ?? throw new global::System.InvalidOperationException("A required query parameter returned null from ToString()."))
                                .AddRequiredParameter("response_type", responseType.ToValueString())
                                .AddRequiredParameter("redirect_uri", redirectUri)
                                .AddOptionalParameter("scope", scope)
                                .AddOptionalParameter("state", state)
                                .AddOptionalParameter("response_mode", responseMode)
                                .AddOptionalParameter("code_challenge", codeChallenge)
                                .AddOptionalParameter("code_challenge_method", codeChallengeMethod?.ToValueString())
                                .AddOptionalParameter("organization_slug", organizationSlug)
                                .AddOptionalParameter("project_ref", projectRef)
                                .AddOptionalParameter("target_flow", targetFlow?.ToValueString())
                                .AddOptionalParameter("idp_hint", idpHint?.ToValueString())
                                .AddOptionalParameter("resource", resource)
                                ;
                            var __path = __pathBuilder.ToString();
                __path = global::Supabase.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Get,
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
                global::Supabase.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareV1AuthorizeUserRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    clientId: clientId,
                    responseType: responseType,
                    redirectUri: redirectUri,
                    scope: scope,
                    state: state,
                    responseMode: responseMode,
                    codeChallenge: codeChallenge,
                    codeChallengeMethod: codeChallengeMethod,
                    organizationSlug: organizationSlug,
                    projectRef: projectRef,
                    targetFlow: targetFlow,
                    idpHint: idpHint,
                    resource: resource);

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
                                operationId: "V1AuthorizeUser",
                                methodName: "V1AuthorizeUserAsync",
                                pathTemplate: "\"/v1/oauth/authorize\"",
                                httpMethod: "GET",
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
                                operationId: "V1AuthorizeUser",
                                methodName: "V1AuthorizeUserAsync",
                                pathTemplate: "\"/v1/oauth/authorize\"",
                                httpMethod: "GET",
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
                                operationId: "V1AuthorizeUser",
                                methodName: "V1AuthorizeUserAsync",
                                pathTemplate: "\"/v1/oauth/authorize\"",
                                httpMethod: "GET",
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
                ProcessV1AuthorizeUserResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Supabase.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Supabase.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "V1AuthorizeUser",
                                methodName: "V1AuthorizeUserAsync",
                                pathTemplate: "\"/v1/oauth/authorize\"",
                                httpMethod: "GET",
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
                                operationId: "V1AuthorizeUser",
                                methodName: "V1AuthorizeUserAsync",
                                pathTemplate: "\"/v1/oauth/authorize\"",
                                httpMethod: "GET",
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

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                return new global::Supabase.AutoSDKHttpResponse(
                                        statusCode: __response.StatusCode,
                                        headers: global::Supabase.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri);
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
                                    return new global::Supabase.AutoSDKHttpResponse(
                                        statusCode: __response.StatusCode,
                                        headers: global::Supabase.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri);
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
    }
}