
#nullable enable

namespace Supabase
{
    /// <summary>
    ///
    /// </summary>
    public enum V1AuthorizeUserIdpHint
    {
        /// <summary>
        ///
        /// </summary>
        Claude,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class V1AuthorizeUserIdpHintExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this V1AuthorizeUserIdpHint value)
        {
            return value switch
            {
                V1AuthorizeUserIdpHint.Claude => "claude",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static V1AuthorizeUserIdpHint? ToEnum(string value)
        {
            return value switch
            {
                "claude" => V1AuthorizeUserIdpHint.Claude,
                _ => null,
            };
        }
    }
}