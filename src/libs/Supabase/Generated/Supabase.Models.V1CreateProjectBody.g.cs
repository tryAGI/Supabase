
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Supabase
{
    /// <summary>
    /// Example: {"db_pass":"correct-horse-battery-staple","name":"acme-prod","organization_slug":"tsrqponmlkjihgfedcba","region":"us-east-1"}
    /// </summary>
    public sealed partial class V1CreateProjectBody
    {
        /// <summary>
        /// Database password
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("db_pass")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DbPass { get; set; }

        /// <summary>
        /// Name of your project
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Deprecated: Use `organization_slug` instead.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organization_id")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public string? OrganizationId { get; set; }

        /// <summary>
        /// Organization slug<br/>
        /// Example: tsrqponmlkjihgfedcba
        /// </summary>
        /// <example>tsrqponmlkjihgfedcba</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("organization_slug")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string OrganizationSlug { get; set; }

        /// <summary>
        /// Subscription Plan is now set on organization level and is ignored in this request
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("plan")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Supabase.JsonConverters.V1CreateProjectBodyPlanJsonConverter))]
        [global::System.Obsolete("This property marked as deprecated.")]
        public global::Supabase.V1CreateProjectBodyPlan? Plan { get; set; }

        /// <summary>
        /// Region you want your server to reside in. Use region_selection instead.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Supabase.JsonConverters.V1CreateProjectBodyRegionJsonConverter))]
        [global::System.Obsolete("This property marked as deprecated.")]
        public global::Supabase.V1CreateProjectBodyRegion? Region { get; set; }

        /// <summary>
        /// Region selection. Only one of region or region_selection can be specified.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region_selection")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Supabase.JsonConverters.OneOfJsonConverter<global::Supabase.V1CreateProjectBodyRegionSelectionVariant1, global::Supabase.V1CreateProjectBodyRegionSelectionVariant2>))]
        public global::Supabase.OneOf<global::Supabase.V1CreateProjectBodyRegionSelectionVariant1, global::Supabase.V1CreateProjectBodyRegionSelectionVariant2>? RegionSelection { get; set; }

        /// <summary>
        /// This field is deprecated and is ignored in this request
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kps_enabled")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public bool? KpsEnabled { get; set; }

        /// <summary>
        /// Desired instance size. Omit this field to always default to the smallest possible size.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("desired_instance_size")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Supabase.JsonConverters.V1CreateProjectBodyDesiredInstanceSizeJsonConverter))]
        public global::Supabase.V1CreateProjectBodyDesiredInstanceSize? DesiredInstanceSize { get; set; }

        /// <summary>
        /// Template URL used to create the project from the CLI.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("template_url")]
        public string? TemplateUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("release_channel")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public object? ReleaseChannel { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("postgres_engine")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public object? PostgresEngine { get; set; }

        /// <summary>
        /// [Experimental] Whether to enable high availability for the project.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("high_availability")]
        public bool? HighAvailability { get; set; }

        /// <summary>
        /// Initial SQL to run on the database. Limited to 1024 characters (1 KiB). For complex database changes, please use migrations https://supabase.com/docs/guides/deployment/database-migrations
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("db_sql")]
        public string? DbSql { get; set; }

        /// <summary>
        /// URL of the authentication site.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_site_url")]
        public string? AuthSiteUrl { get; set; }

        /// <summary>
        /// Schemas exposed by the data API.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data_api_exposed_schemas")]
        public global::System.Collections.Generic.IList<string>? DataApiExposedSchemas { get; set; }

        /// <summary>
        /// Whether to use the API schema for the data API.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data_api_use_api_schema")]
        public bool? DataApiUseApiSchema { get; set; }

        /// <summary>
        /// Force revoke default privileges for the data API. This flag will be ignored if the organization enforces `true` by default, and cannot be overridden.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data_api_revoke_default_privileges")]
        public bool? DataApiRevokeDefaultPrivileges { get; set; }

        /// <summary>
        /// GitHub installation ID for linkage. Must first grant access to the repository on the Dashboard.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("github_installation_id")]
        public long? GithubInstallationId { get; set; }

        /// <summary>
        /// GitHub repository ID for linkage. Must first grant access to the repository on the Dashboard.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("github_repository_id")]
        public long? GithubRepositoryId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="V1CreateProjectBody" /> class.
        /// </summary>
        /// <param name="dbPass">
        /// Database password
        /// </param>
        /// <param name="name">
        /// Name of your project
        /// </param>
        /// <param name="organizationSlug">
        /// Organization slug<br/>
        /// Example: tsrqponmlkjihgfedcba
        /// </param>
        /// <param name="regionSelection">
        /// Region selection. Only one of region or region_selection can be specified.
        /// </param>
        /// <param name="desiredInstanceSize">
        /// Desired instance size. Omit this field to always default to the smallest possible size.
        /// </param>
        /// <param name="templateUrl">
        /// Template URL used to create the project from the CLI.
        /// </param>
        /// <param name="highAvailability">
        /// [Experimental] Whether to enable high availability for the project.
        /// </param>
        /// <param name="dbSql">
        /// Initial SQL to run on the database. Limited to 1024 characters (1 KiB). For complex database changes, please use migrations https://supabase.com/docs/guides/deployment/database-migrations
        /// </param>
        /// <param name="authSiteUrl">
        /// URL of the authentication site.
        /// </param>
        /// <param name="dataApiExposedSchemas">
        /// Schemas exposed by the data API.
        /// </param>
        /// <param name="dataApiUseApiSchema">
        /// Whether to use the API schema for the data API.
        /// </param>
        /// <param name="dataApiRevokeDefaultPrivileges">
        /// Force revoke default privileges for the data API. This flag will be ignored if the organization enforces `true` by default, and cannot be overridden.
        /// </param>
        /// <param name="githubInstallationId">
        /// GitHub installation ID for linkage. Must first grant access to the repository on the Dashboard.
        /// </param>
        /// <param name="githubRepositoryId">
        /// GitHub repository ID for linkage. Must first grant access to the repository on the Dashboard.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public V1CreateProjectBody(
            string dbPass,
            string name,
            string organizationSlug,
            global::Supabase.OneOf<global::Supabase.V1CreateProjectBodyRegionSelectionVariant1, global::Supabase.V1CreateProjectBodyRegionSelectionVariant2>? regionSelection,
            global::Supabase.V1CreateProjectBodyDesiredInstanceSize? desiredInstanceSize,
            string? templateUrl,
            bool? highAvailability,
            string? dbSql,
            string? authSiteUrl,
            global::System.Collections.Generic.IList<string>? dataApiExposedSchemas,
            bool? dataApiUseApiSchema,
            bool? dataApiRevokeDefaultPrivileges,
            long? githubInstallationId,
            long? githubRepositoryId)
        {
            this.DbPass = dbPass ?? throw new global::System.ArgumentNullException(nameof(dbPass));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.OrganizationSlug = organizationSlug ?? throw new global::System.ArgumentNullException(nameof(organizationSlug));
            this.RegionSelection = regionSelection;
            this.DesiredInstanceSize = desiredInstanceSize;
            this.TemplateUrl = templateUrl;
            this.HighAvailability = highAvailability;
            this.DbSql = dbSql;
            this.AuthSiteUrl = authSiteUrl;
            this.DataApiExposedSchemas = dataApiExposedSchemas;
            this.DataApiUseApiSchema = dataApiUseApiSchema;
            this.DataApiRevokeDefaultPrivileges = dataApiRevokeDefaultPrivileges;
            this.GithubInstallationId = githubInstallationId;
            this.GithubRepositoryId = githubRepositoryId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="V1CreateProjectBody" /> class.
        /// </summary>
        public V1CreateProjectBody()
        {
        }

    }
}