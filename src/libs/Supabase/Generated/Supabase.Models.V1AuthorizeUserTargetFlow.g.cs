
#nullable enable

namespace Supabase
{
    /// <summary>
    ///
    /// </summary>
    public enum V1AuthorizeUserTargetFlow
    {
        /// <summary>
        ///
        /// </summary>
        ChatgptSiwc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class V1AuthorizeUserTargetFlowExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this V1AuthorizeUserTargetFlow value)
        {
            return value switch
            {
                V1AuthorizeUserTargetFlow.ChatgptSiwc => "chatgpt_siwc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static V1AuthorizeUserTargetFlow? ToEnum(string value)
        {
            return value switch
            {
                "chatgpt_siwc" => V1AuthorizeUserTargetFlow.ChatgptSiwc,
                _ => null,
            };
        }
    }
}