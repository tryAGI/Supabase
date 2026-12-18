
#nullable enable

namespace Supabase
{
    /// <summary>
    ///
    /// </summary>
    public enum ProjectOAuthTokenResponseOutputIssuedTokenType
    {
        /// <summary>
        ///
        /// </summary>
        Urn_ietf_params_oauth_tokenType_accessToken,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProjectOAuthTokenResponseOutputIssuedTokenTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProjectOAuthTokenResponseOutputIssuedTokenType value)
        {
            return value switch
            {
                ProjectOAuthTokenResponseOutputIssuedTokenType.Urn_ietf_params_oauth_tokenType_accessToken => "urn:ietf:params:oauth:token-type:access_token",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProjectOAuthTokenResponseOutputIssuedTokenType? ToEnum(string value)
        {
            return value switch
            {
                "urn:ietf:params:oauth:token-type:access_token" => ProjectOAuthTokenResponseOutputIssuedTokenType.Urn_ietf_params_oauth_tokenType_accessToken,
                _ => null,
            };
        }
    }
}