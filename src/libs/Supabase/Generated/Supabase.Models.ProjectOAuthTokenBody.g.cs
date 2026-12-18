
#nullable enable

namespace Supabase
{
    /// <summary>
    /// Example: {"grant_type":"urn:ietf:params:oauth:grant-type:token-exchange","subject_token":"eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.example.signature","subject_token_type":"urn:ietf:params:oauth:token-type:jwt"}
    /// </summary>
    public sealed partial class ProjectOAuthTokenBody
    {
        /// <summary>
        /// Must be urn:ietf:params:oauth:grant-type:token-exchange.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("grant_type")]
        public string? GrantType { get; set; }

        /// <summary>
        /// Token to exchange. Beta - accepts Vercel Integrations OIDC tokens.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject_token")]
        public string? SubjectToken { get; set; }

        /// <summary>
        /// Accepted values depend on the issuer. Vercel Integrations uses urn:ietf:params:oauth:token-type:jwt.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject_token_type")]
        public string? SubjectTokenType { get; set; }

        /// <summary>
        /// Only urn:ietf:params:oauth:token-type:access_token is supported.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requested_token_type")]
        public string? RequestedTokenType { get; set; }

        /// <summary>
        /// When given, must equal the project ref in the path.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audience")]
        public string? Audience { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectOAuthTokenBody" /> class.
        /// </summary>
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProjectOAuthTokenBody(
            string? grantType,
            string? subjectToken,
            string? subjectTokenType,
            string? requestedTokenType,
            string? audience)
        {
            this.GrantType = grantType;
            this.SubjectToken = subjectToken;
            this.SubjectTokenType = subjectTokenType;
            this.RequestedTokenType = requestedTokenType;
            this.Audience = audience;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectOAuthTokenBody" /> class.
        /// </summary>
        public ProjectOAuthTokenBody()
        {
        }

    }
}