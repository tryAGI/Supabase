
#nullable enable

namespace Supabase
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProjectOAuthTokenResponseOutput
    {
        /// <summary>
        /// JWT signed with the project key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access_token")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string AccessToken { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issued_token_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Supabase.JsonConverters.ProjectOAuthTokenResponseOutputIssuedTokenTypeJsonConverter))]
        public global::Supabase.ProjectOAuthTokenResponseOutputIssuedTokenType IssuedTokenType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Supabase.JsonConverters.ProjectOAuthTokenResponseOutputTokenTypeJsonConverter))]
        public global::Supabase.ProjectOAuthTokenResponseOutputTokenType TokenType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_in")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long ExpiresIn { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectOAuthTokenResponseOutput" /> class.
        /// </summary>
        /// <param name="accessToken">
        /// JWT signed with the project key.
        /// </param>
        /// <param name="expiresIn"></param>
        /// <param name="issuedTokenType"></param>
        /// <param name="tokenType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProjectOAuthTokenResponseOutput(
            string accessToken,
            long expiresIn,
            global::Supabase.ProjectOAuthTokenResponseOutputIssuedTokenType issuedTokenType,
            global::Supabase.ProjectOAuthTokenResponseOutputTokenType tokenType)
        {
            this.AccessToken = accessToken ?? throw new global::System.ArgumentNullException(nameof(accessToken));
            this.IssuedTokenType = issuedTokenType;
            this.TokenType = tokenType;
            this.ExpiresIn = expiresIn;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectOAuthTokenResponseOutput" /> class.
        /// </summary>
        public ProjectOAuthTokenResponseOutput()
        {
        }

    }
}