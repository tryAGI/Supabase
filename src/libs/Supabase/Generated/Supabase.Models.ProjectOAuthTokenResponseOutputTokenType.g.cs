
#nullable enable

namespace Supabase
{
    /// <summary>
    ///
    /// </summary>
    public enum ProjectOAuthTokenResponseOutputTokenType
    {
        /// <summary>
        ///
        /// </summary>
        Bearer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProjectOAuthTokenResponseOutputTokenTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProjectOAuthTokenResponseOutputTokenType value)
        {
            return value switch
            {
                ProjectOAuthTokenResponseOutputTokenType.Bearer => "Bearer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProjectOAuthTokenResponseOutputTokenType? ToEnum(string value)
        {
            return value switch
            {
                "Bearer" => ProjectOAuthTokenResponseOutputTokenType.Bearer,
                _ => null,
            };
        }
    }
}