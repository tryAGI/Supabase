#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Supabase
{
    public partial interface IProjectsClient
    {
        /// <summary>
        /// Create a project
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.V1ProjectResponseOutput> V1CreateAProjectAsync(

            global::Supabase.V1CreateProjectBody request,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a project
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Supabase.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.AutoSDKHttpResponse<global::Supabase.V1ProjectResponseOutput>> V1CreateAProjectAsResponseAsync(

            global::Supabase.V1CreateProjectBody request,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a project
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Supabase.V1ProjectResponseOutput> V1CreateAProjectAsync(
            string dbPass,
            string name,
            string organizationSlug,
            global::Supabase.OneOf<global::Supabase.V1CreateProjectBodyRegionSelectionVariant1, global::Supabase.V1CreateProjectBodyRegionSelectionVariant2>? regionSelection = default,
            global::Supabase.V1CreateProjectBodyDesiredInstanceSize? desiredInstanceSize = default,
            string? templateUrl = default,
            bool? highAvailability = default,
            string? dbSql = default,
            string? authSiteUrl = default,
            global::System.Collections.Generic.IList<string>? dataApiExposedSchemas = default,
            bool? dataApiUseApiSchema = default,
            bool? dataApiRevokeDefaultPrivileges = default,
            long? githubInstallationId = default,
            long? githubRepositoryId = default,
            global::Supabase.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}