
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Supabase
{
    /// <summary>
    /// Example: {"oidc_issuer_url":"https://login.acme.com","jwks_url":"https://login.acme.com/.well-known/jwks.json"}
    /// </summary>
    public sealed partial class CreateThirdPartyAuthBody
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("oidc_issuer_url")]
        public string? OidcIssuerUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("jwks_url")]
        public string? JwksUrl { get; set; }

        /// <summary>
        /// Deprecated: has no effect. Signing keys are only resolved from `jwks_url` or `oidc_issuer_url`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_jwks")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public object? CustomJwks { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateThirdPartyAuthBody" /> class.
        /// </summary>
        /// <param name="oidcIssuerUrl"></param>
        /// <param name="jwksUrl"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateThirdPartyAuthBody(
            string? oidcIssuerUrl,
            string? jwksUrl)
        {
            this.OidcIssuerUrl = oidcIssuerUrl;
            this.JwksUrl = jwksUrl;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateThirdPartyAuthBody" /> class.
        /// </summary>
        public CreateThirdPartyAuthBody()
        {
        }

    }
}