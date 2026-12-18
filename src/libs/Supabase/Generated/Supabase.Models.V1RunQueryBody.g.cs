
#nullable enable

namespace Supabase
{
    /// <summary>
    /// Example: {"query":"select * from pg_stat_activity limit 1;","read_only":true,"disable_statement_timeout":false}
    /// </summary>
    public sealed partial class V1RunQueryBody
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("query")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Query { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("parameters")]
        public global::System.Collections.Generic.IList<object>? Parameters { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("read_only")]
        public bool? ReadOnly { get; set; }

        /// <summary>
        /// Disable statement timeout for the query. Role-based or global timeout <br/>
        ///         still apply https://supabase.com/docs/guides/database/postgres/timeouts<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disable_statement_timeout")]
        public bool? DisableStatementTimeout { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="V1RunQueryBody" /> class.
        /// </summary>
        /// <param name="query"></param>
        /// <param name="parameters"></param>
        /// <param name="readOnly"></param>
        /// <param name="disableStatementTimeout">
        /// Disable statement timeout for the query. Role-based or global timeout <br/>
        ///         still apply https://supabase.com/docs/guides/database/postgres/timeouts<br/>
        /// Default Value: true
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public V1RunQueryBody(
            string query,
            global::System.Collections.Generic.IList<object>? parameters,
            bool? readOnly,
            bool? disableStatementTimeout)
        {
            this.Query = query ?? throw new global::System.ArgumentNullException(nameof(query));
            this.Parameters = parameters;
            this.ReadOnly = readOnly;
            this.DisableStatementTimeout = disableStatementTimeout;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="V1RunQueryBody" /> class.
        /// </summary>
        public V1RunQueryBody()
        {
        }

    }
}