
#nullable enable

namespace Supabase
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListProvidersResponseOutputItemSaml
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("entity_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EntityId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata_url")]
        public string? MetadataUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata_xml")]
        public string? MetadataXml { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attribute_mapping")]
        public global::Supabase.ListProvidersResponseOutputItemSamlAttributeMapping? AttributeMapping { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name_id_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Supabase.JsonConverters.ListProvidersResponseOutputItemSamlNameIdFormatJsonConverter))]
        public global::Supabase.ListProvidersResponseOutputItemSamlNameIdFormat? NameIdFormat { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dedicated_scope")]
        public bool? DedicatedScope { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListProvidersResponseOutputItemSaml" /> class.
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="metadataUrl"></param>
        /// <param name="metadataXml"></param>
        /// <param name="attributeMapping"></param>
        /// <param name="nameIdFormat"></param>
        /// <param name="dedicatedScope"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListProvidersResponseOutputItemSaml(
            string entityId,
            string? metadataUrl,
            string? metadataXml,
            global::Supabase.ListProvidersResponseOutputItemSamlAttributeMapping? attributeMapping,
            global::Supabase.ListProvidersResponseOutputItemSamlNameIdFormat? nameIdFormat,
            bool? dedicatedScope)
        {
            this.EntityId = entityId ?? throw new global::System.ArgumentNullException(nameof(entityId));
            this.MetadataUrl = metadataUrl;
            this.MetadataXml = metadataXml;
            this.AttributeMapping = attributeMapping;
            this.NameIdFormat = nameIdFormat;
            this.DedicatedScope = dedicatedScope;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListProvidersResponseOutputItemSaml" /> class.
        /// </summary>
        public ListProvidersResponseOutputItemSaml()
        {
        }

    }
}