
#nullable enable

namespace Supabase
{
    /// <summary>
    ///
    /// </summary>
    public enum ActionRunApiErrorStep
    {
        /// <summary>
        ///
        /// </summary>
        Clone,
        /// <summary>
        ///
        /// </summary>
        Configure,
        /// <summary>
        ///
        /// </summary>
        Deploy,
        /// <summary>
        ///
        /// </summary>
        Health,
        /// <summary>
        ///
        /// </summary>
        Migrate,
        /// <summary>
        ///
        /// </summary>
        Pull,
        /// <summary>
        ///
        /// </summary>
        Seed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ActionRunApiErrorStepExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ActionRunApiErrorStep value)
        {
            return value switch
            {
                ActionRunApiErrorStep.Clone => "clone",
                ActionRunApiErrorStep.Configure => "configure",
                ActionRunApiErrorStep.Deploy => "deploy",
                ActionRunApiErrorStep.Health => "health",
                ActionRunApiErrorStep.Migrate => "migrate",
                ActionRunApiErrorStep.Pull => "pull",
                ActionRunApiErrorStep.Seed => "seed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ActionRunApiErrorStep? ToEnum(string value)
        {
            return value switch
            {
                "clone" => ActionRunApiErrorStep.Clone,
                "configure" => ActionRunApiErrorStep.Configure,
                "deploy" => ActionRunApiErrorStep.Deploy,
                "health" => ActionRunApiErrorStep.Health,
                "migrate" => ActionRunApiErrorStep.Migrate,
                "pull" => ActionRunApiErrorStep.Pull,
                "seed" => ActionRunApiErrorStep.Seed,
                _ => null,
            };
        }
    }
}