#nullable enable

namespace Supabase
{
    public partial interface IOAuthClient
    {
        /// <summary>
        /// Exchange a workload token for a short-lived project JWT<br/>
        /// RFC 8693 token exchange (`urn:ietf:params:oauth:grant-type:token-exchange`). Trades a Vercel Integrations OIDC token for a short-lived JWT signed with the project key, which project services such as Auth admin and Edge Functions accept. Needs no client credentials: the subject token is the credential. Use `/v1/oauth/token` for Management API tokens.<br/>
        /// This endpoint is currently in its **Beta** stage.
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.ProjectOAuthTokenResponseOutput> V1ExchangeProjectTokenAsync(
            string @ref,

            global::Supabase.ProjectOAuthTokenBody request,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Exchange a workload token for a short-lived project JWT<br/>
        /// RFC 8693 token exchange (`urn:ietf:params:oauth:grant-type:token-exchange`). Trades a Vercel Integrations OIDC token for a short-lived JWT signed with the project key, which project services such as Auth admin and Edge Functions accept. Needs no client credentials: the subject token is the credential. Use `/v1/oauth/token` for Management API tokens.<br/>
        /// This endpoint is currently in its **Beta** stage.
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.AutoSDKHttpResponse<global::Supabase.ProjectOAuthTokenResponseOutput>> V1ExchangeProjectTokenAsResponseAsync(
            string @ref,

            global::Supabase.ProjectOAuthTokenBody request,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Exchange a workload token for a short-lived project JWT<br/>
        /// RFC 8693 token exchange (`urn:ietf:params:oauth:grant-type:token-exchange`). Trades a Vercel Integrations OIDC token for a short-lived JWT signed with the project key, which project services such as Auth admin and Edge Functions accept. Needs no client credentials: the subject token is the credential. Use `/v1/oauth/token` for Management API tokens.<br/>
        /// This endpoint is currently in its **Beta** stage.
        /// </summary>
        /// <param name="ref">
        /// Example: abcdefghijklmnopqrst
        /// </param>
        /// <param name="grantType">
        /// Must be urn:ietf:params:oauth:grant-type:token-exchange.
        /// </param>
        /// <param name="subjectToken">
        /// Token to exchange. Beta - accepts Vercel Integrations OIDC tokens.
        /// </param>
        /// <param name="subjectTokenType">
        /// Accepted values depend on the issuer. Vercel Integrations uses urn:ietf:params:oauth:token-type:jwt.
        /// </param>
        /// <param name="requestedTokenType">
        /// Only urn:ietf:params:oauth:token-type:access_token is supported.
        /// </param>
        /// <param name="audience">
        /// When given, must equal the project ref in the path.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.ProjectOAuthTokenResponseOutput> V1ExchangeProjectTokenAsync(
            string @ref,
            string? grantType = default,
            string? subjectToken = default,
            string? subjectTokenType = default,
            string? requestedTokenType = default,
            string? audience = default,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}