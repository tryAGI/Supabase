
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Supabase
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Supabase.BranchDetailResponseOutput? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.BranchDetailResponseOutputStatus? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateBranchBody? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateBranchBodyStatus? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.BranchResponseOutput? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Guid? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.BranchResponseOutputStatus? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.BranchResponseOutputPreviewProjectStatus? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.PlanGateErrorBody? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.PlanGateErrorBodyError? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.PlanGateErrorBodyErrorCode? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.BranchDeleteResponseOutput? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.BranchDeleteResponseOutputMessage? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.BranchActionBody? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.BranchUpdateResponseOutput? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.BranchUpdateResponseOutputMessage? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.BranchRestoreResponseOutput? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.BranchRestoreResponseOutputMessage? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ProjectWithDatabaseResponseOutput? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ProjectWithDatabaseResponseOutputStatus? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ProjectWithDatabaseResponseOutputDatabase? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1CreateProjectBody? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1CreateProjectBodyPlan? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1CreateProjectBodyRegion? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OneOf<global::Supabase.V1CreateProjectBodyRegionSelectionVariant1, global::Supabase.V1CreateProjectBodyRegionSelectionVariant2>? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1CreateProjectBodyRegionSelectionVariant1? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1CreateProjectBodyRegionSelectionVariant1Type? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1CreateProjectBodyRegionSelectionVariant1Code? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1CreateProjectBodyRegionSelectionVariant2? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1CreateProjectBodyRegionSelectionVariant2Type? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1CreateProjectBodyRegionSelectionVariant2Code? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1CreateProjectBodyDesiredInstanceSize? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ProjectResponseOutput? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ProjectResponseOutputStatus? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RegionsInfoV1Output? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RegionsInfoV1OutputRecommendations? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RegionsInfoV1OutputRecommendationsSmartGroup? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RegionsInfoV1OutputRecommendationsSmartGroupCode? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RegionsInfoV1OutputRecommendationsSmartGroupType? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.RegionsInfoV1OutputRecommendationsSpecificItem>? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RegionsInfoV1OutputRecommendationsSpecificItem? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RegionsInfoV1OutputRecommendationsSpecificItemCode? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RegionsInfoV1OutputRecommendationsSpecificItemType? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RegionsInfoV1OutputRecommendationsSpecificItemProvider? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RegionsInfoV1OutputRecommendationsSpecificItemStatus? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RegionsInfoV1OutputAll? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.RegionsInfoV1OutputAllSmartGroupItem>? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RegionsInfoV1OutputAllSmartGroupItem? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RegionsInfoV1OutputAllSmartGroupItemCode? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RegionsInfoV1OutputAllSmartGroupItemType? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.RegionsInfoV1OutputAllSpecificItem>? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RegionsInfoV1OutputAllSpecificItem? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RegionsInfoV1OutputAllSpecificItemCode? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RegionsInfoV1OutputAllSpecificItemType? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RegionsInfoV1OutputAllSpecificItemProvider? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RegionsInfoV1OutputAllSpecificItemStatus? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OrganizationResponseV1Output? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateOrganizationV1? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OAuthTokenBody? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OAuthTokenBodyGrantType? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OAuthTokenResponseOutput? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OAuthTokenResponseOutputTokenType? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OAuthRevokeTokenBody? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SnippetListOutput? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.SnippetListOutputDataItem>? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SnippetListOutputDataItem? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SnippetListOutputDataItemType? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SnippetListOutputDataItemVisibility? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SnippetListOutputDataItemProject? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SnippetListOutputDataItemOwner? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SnippetListOutputDataItemUpdatedBy? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SnippetResponseOutput? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SnippetResponseOutputType? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SnippetResponseOutputVisibility? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SnippetResponseOutputProject? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SnippetResponseOutputOwner? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SnippetResponseOutputUpdatedBy? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SnippetResponseOutputContent? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ProfileResponseOutput? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.ListActionRunResponseOutputItem>? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListActionRunResponseOutputItem? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.ListActionRunResponseOutputItemRunStep>? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListActionRunResponseOutputItemRunStep? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListActionRunResponseOutputItemRunStepName? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListActionRunResponseOutputItemRunStepStatus? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ActionRunResponseOutput? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.ActionRunResponseOutputRunStep>? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ActionRunResponseOutputRunStep? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ActionRunResponseOutputRunStepName? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ActionRunResponseOutputRunStepStatus? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ActionRunApiError? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ActionRunApiErrorStep? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateRunStatusBody? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateRunStatusBodyClone? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateRunStatusBodyPull? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateRunStatusBodyHealth? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateRunStatusBodyConfigure? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateRunStatusBodyMigrate? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateRunStatusBodySeed? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateRunStatusBodyDeploy? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.ActionRunApiError>? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateRunStatusResponseOutput? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateRunStatusResponseOutputMessage? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ApiKeyResponseOutput? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ApiKeyResponseOutputType? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.LegacyApiKeysResponseOutput? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateApiKeyBody? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateApiKeyBodyType? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateApiKeyBody? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateBranchBody? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateBranchBodyDesiredInstanceSize? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateBranchBodyReleaseChannel? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateBranchBodyPostgresEngine? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JsonValueOutput? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.JsonValueOutput?>? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Supabase.JsonValueOutput?>? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateCustomHostnameResponseOutput? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateCustomHostnameResponseOutputStatus? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateCustomHostnameResponseOutputData? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateCustomHostnameResponseOutputDataResult? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateCustomHostnameResponseOutputDataResultSsl? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.UpdateCustomHostnameResponseOutputDataResultSslValidationRecord>? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateCustomHostnameResponseOutputDataResultSslValidationRecord? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.UpdateCustomHostnameResponseOutputDataResultSslValidationError>? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateCustomHostnameResponseOutputDataResultSslValidationError? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateCustomHostnameResponseOutputDataResultOwnershipVerification? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateCustomHostnameBody? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitAccessRequestRequest? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitAccessRequestRequestState? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkBanResponseOutput? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkBanResponseEnrichedOutput? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.NetworkBanResponseEnrichedOutputBannedIpv4Addresse>? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkBanResponseEnrichedOutputBannedIpv4Addresse? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RemoveNetworkBanRequest? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsResponseOutput? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsResponseOutputEntitlement? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsResponseOutputConfig? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsResponseOutputOldConfig? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsResponseOutputPendingConfig? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsResponseOutputStatus? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsRequest? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsPatchRequest? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsPatchRequestAdd? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsPatchRequestRemove? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsV2ResponseOutput? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsV2ResponseOutputEntitlement? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsV2ResponseOutputConfig? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.NetworkRestrictionsV2ResponseOutputConfigDbAllowedCidr>? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsV2ResponseOutputConfigDbAllowedCidr? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsV2ResponseOutputConfigDbAllowedCidrType? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsV2ResponseOutputOldConfig? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.NetworkRestrictionsV2ResponseOutputOldConfigDbAllowedCidr>? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsV2ResponseOutputOldConfigDbAllowedCidr? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsV2ResponseOutputOldConfigDbAllowedCidrType? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsV2ResponseOutputStatus? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsReviewRequest? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.NetworkRestrictionsReviewRequestAction? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.PgsodiumConfigResponseOutput? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdatePgsodiumConfigBody? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.PostgrestConfigWithJWTSecretResponseOutput? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1UpdatePostgrestConfigBody? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1PostgrestConfigResponseOutput? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ProjectRefResponseOutput? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1UpdateProjectBody? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SecretResponseOutput? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.CreateSecretBodyItem>? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSecretBodyItem? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SslEnforcementResponseOutput? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SslEnforcementResponseOutputCurrentConfig? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SslEnforcementRequest? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SslEnforcementRequestRequestedConfig? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.TypescriptResponseOutput? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.VanitySubdomainConfigResponseOutput? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.VanitySubdomainConfigResponseOutputStatus? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.VanitySubdomainBody? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SubdomainAvailabilityResponseOutput? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ActivateVanitySubdomainResponseOutput? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpgradeDatabaseBody? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpgradeDatabaseBodyReleaseChannel? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeInitiateResponseOutput? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutput? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputCurrentAppVersionReleaseChannel? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.ProjectUpgradeEligibilityResponseOutputTargetUpgradeVersion>? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputTargetUpgradeVersion? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputTargetUpgradeVersionPostgresVersion? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputTargetUpgradeVersionReleaseChannel? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant1? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant1Type? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant2? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant2Type? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant3? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant3Type? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant4? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant4Type? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant5? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant5Type? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant6? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant6Type? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant7? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant7Type? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant7ObjTypeVariant1? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant7ObjTypeVariant2? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant8? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant8Type? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant9? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant9Type? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant10? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant10Type? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant11? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant11Type? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant12? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputValidationErrorVariant12Type? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputWarningVariant1? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputWarningVariant1Type? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputWarningVariant2? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputWarningVariant2Type? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputWarningVariant3? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputWarningVariant3Type? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputWarningVariant4? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputWarningVariant4Type? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputWarningVariant5? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectUpgradeEligibilityResponseOutputWarningVariant5Type? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DatabaseUpgradeStatusResponseOutput? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DatabaseUpgradeStatusResponseOutputDatabaseUpgradeStatus? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DatabaseUpgradeStatusResponseOutputDatabaseUpgradeStatusError? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DatabaseUpgradeStatusResponseOutputDatabaseUpgradeStatusProgress? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ReadOnlyStatusResponseOutput? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SetUpReadReplicaBody? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SetUpReadReplicaBodyReadReplicaRegion? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RemoveReadReplicaBody? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ServiceHealthResponseOutput? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ServiceHealthResponseOutputName? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ServiceHealthResponseOutputStatus? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ServiceHealthResponseOutputInfoVariant1? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ServiceHealthResponseOutputInfoVariant1Name? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ServiceHealthResponseOutputInfoVariant2? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ServiceHealthResponseOutputInfoVariant3? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SigningKeyResponseOutput? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SigningKeyResponseOutputAlgorithm? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SigningKeyResponseOutputStatus? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBody? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyAlgorithm? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyStatus? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant1? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant1Use? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.CreateSigningKeyBodyPrivateJwkVariant1KeyOp>? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant1KeyOp? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant1Kty? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant1Alg? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant1E? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant2? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant2Use? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.CreateSigningKeyBodyPrivateJwkVariant2KeyOp>? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant2KeyOp? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant2Kty? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant2Alg? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant2Crv? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant3? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant3Use? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.CreateSigningKeyBodyPrivateJwkVariant3KeyOp>? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant3KeyOp? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant3Kty? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant3Alg? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant3Crv? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant4? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant4Use? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.CreateSigningKeyBodyPrivateJwkVariant4KeyOp>? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant4KeyOp? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant4Kty? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateSigningKeyBodyPrivateJwkVariant4Alg? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SigningKeysResponseOutput? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.SigningKeysResponseOutputKey>? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SigningKeysResponseOutputKey? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SigningKeysResponseOutputKeyAlgorithm? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SigningKeysResponseOutputKeyStatus? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateSigningKeyBody? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateSigningKeyBodyStatus? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.AuthConfigResponseOutput? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.AuthConfigResponseOutputDbMaxPoolSizeUnit? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.AuthConfigResponseOutputPasswordRequiredCharacters? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.AuthConfigResponseOutputSecurityCaptchaProvider? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.AuthConfigResponseOutputSmsProvider? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateAuthConfigBody? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateAuthConfigBodySecurityCaptchaProvider? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateAuthConfigBodyPasswordRequiredCharacters? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateAuthConfigBodySmsProvider? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateAuthConfigBodyDbMaxPoolSizeUnit? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateThirdPartyAuthBody? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ThirdPartyAuthOutput? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.GetProjectAvailableRestoreVersionsResponseOutput? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.GetProjectAvailableRestoreVersionsResponseOutputAvailableVersion>? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.GetProjectAvailableRestoreVersionsResponseOutputAvailableVersion? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.GetProjectAvailableRestoreVersionsResponseOutputAvailableVersionReleaseChannel? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.GetProjectAvailableRestoreVersionsResponseOutputAvailableVersionPostgresEngine? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutput? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.ListProjectAddonsResponseOutputSelectedAddon>? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputSelectedAddon? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputSelectedAddonType? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputSelectedAddonVariant? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputSelectedAddonVariantIdVariant1? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputSelectedAddonVariantIdVariant2? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputSelectedAddonVariantIdVariant3? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputSelectedAddonVariantIdVariant4? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputSelectedAddonVariantIdVariant5? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputSelectedAddonVariantIdVariant6? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputSelectedAddonVariantIdVariant7? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputSelectedAddonVariantIdVariant8? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputSelectedAddonVariantPrice? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputSelectedAddonVariantPriceType? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputSelectedAddonVariantPriceInterval? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.ListProjectAddonsResponseOutputAvailableAddon>? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputAvailableAddon? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputAvailableAddonType? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.ListProjectAddonsResponseOutputAvailableAddonVariant>? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputAvailableAddonVariant? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputAvailableAddonVariantIdVariant1? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputAvailableAddonVariantIdVariant2? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputAvailableAddonVariantIdVariant3? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputAvailableAddonVariantIdVariant4? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputAvailableAddonVariantIdVariant5? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputAvailableAddonVariantIdVariant6? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputAvailableAddonVariantIdVariant7? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputAvailableAddonVariantIdVariant8? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputAvailableAddonVariantPrice? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputAvailableAddonVariantPriceType? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProjectAddonsResponseOutputAvailableAddonVariantPriceInterval? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ApplyProjectAddonBody? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ApplyProjectAddonBodyAddonVariantVariant1? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ApplyProjectAddonBodyAddonVariantVariant2? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ApplyProjectAddonBodyAddonVariantVariant3? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ApplyProjectAddonBodyAddonVariantVariant4? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ApplyProjectAddonBodyAddonType? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectClaimTokenResponseOutput? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateProjectClaimTokenResponseOutput? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectOAuthTokenBody? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectOAuthTokenResponseOutput? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectOAuthTokenResponseOutputIssuedTokenType? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ProjectOAuthTokenResponseOutputTokenType? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ProjectAdvisorsResponseOutput? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.V1ProjectAdvisorsResponseOutputLint>? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ProjectAdvisorsResponseOutputLint? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ProjectAdvisorsResponseOutputLintName? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ProjectAdvisorsResponseOutputLintLevel? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ProjectAdvisorsResponseOutputLintFacing? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.V1ProjectAdvisorsResponseOutputLintCategorie>? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ProjectAdvisorsResponseOutputLintCategorie? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ProjectAdvisorsResponseOutputLintMetadata? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ProjectAdvisorsResponseOutputLintMetadataType? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<double>? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.AnalyticsResponseOutput? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.AnyOf<string, global::Supabase.AnalyticsResponseOutputError>? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.AnalyticsResponseOutputError? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.AnalyticsResponseOutputErrorError>? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.AnalyticsResponseOutputErrorError? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1PostProjectLogsBody? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetUsageApiCountResponseOutput? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.V1GetUsageApiCountResponseOutputResultItem>? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetUsageApiCountResponseOutputResultItem? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.AnyOf<string, global::Supabase.V1GetUsageApiCountResponseOutputError>? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetUsageApiCountResponseOutputError? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.V1GetUsageApiCountResponseOutputErrorError>? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetUsageApiCountResponseOutputErrorError? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetUsageApiRequestsCountResponseOutput? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.V1GetUsageApiRequestsCountResponseOutputResultItem>? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetUsageApiRequestsCountResponseOutputResultItem? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.AnyOf<string, global::Supabase.V1GetUsageApiRequestsCountResponseOutputError>? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetUsageApiRequestsCountResponseOutputError? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.V1GetUsageApiRequestsCountResponseOutputErrorError>? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetUsageApiRequestsCountResponseOutputErrorError? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateRoleBody? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateRoleResponseOutput? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DeleteRolesResponseOutput? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DeleteRolesResponseOutputMessage? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.V1ListMigrationsResponseOutputItem>? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ListMigrationsResponseOutputItem? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1CreateMigrationBody? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1UpsertMigrationBody? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetMigrationResponseOutput? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1PatchMigrationBody? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1RunQueryBody? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ReadOnlyQueryBody? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.GetProjectDbMetadataResponseOutput? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.GetProjectDbMetadataResponseOutputDatabase>? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.GetProjectDbMetadataResponseOutputDatabase? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.GetProjectDbMetadataResponseOutputDatabaseSchema>? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.GetProjectDbMetadataResponseOutputDatabaseSchema? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1UpdatePasswordBody? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1UpdatePasswordResponseOutput? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitAccessResponseOutput? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.JitAccessResponseOutputUserRole>? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitAccessResponseOutputUserRole? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitAccessResponseOutputUserRoleAllowedNetworks? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.JitAccessResponseOutputUserRoleAllowedNetworksAllowedCidr>? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitAccessResponseOutputUserRoleAllowedNetworksAllowedCidr? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.JitAccessResponseOutputUserRoleAllowedNetworksAllowedCidrsV6Item>? Type404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitAccessResponseOutputUserRoleAllowedNetworksAllowedCidrsV6Item? Type405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.AuthorizeJitAccessBody? Type406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitAuthorizeAccessResponseOutput? Type407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitAuthorizeAccessResponseOutputUserRole? Type408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitAuthorizeAccessResponseOutputUserRoleAllowedNetworks? Type409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.JitAuthorizeAccessResponseOutputUserRoleAllowedNetworksAllowedCidr>? Type410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitAuthorizeAccessResponseOutputUserRoleAllowedNetworksAllowedCidr? Type411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.JitAuthorizeAccessResponseOutputUserRoleAllowedNetworksAllowedCidrsV6Item>? Type412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitAuthorizeAccessResponseOutputUserRoleAllowedNetworksAllowedCidrsV6Item? Type413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitListAccessResponseOutput? Type414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.AnyOf<global::Supabase.JitListAccessResponseOutputItemVariant1, global::Supabase.JitListAccessResponseOutputItemVariant2>>? Type415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.AnyOf<global::Supabase.JitListAccessResponseOutputItemVariant1, global::Supabase.JitListAccessResponseOutputItemVariant2>? Type416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitListAccessResponseOutputItemVariant1? Type417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.JitListAccessResponseOutputItemVariant1UserRole>? Type418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitListAccessResponseOutputItemVariant1UserRole? Type419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitListAccessResponseOutputItemVariant1UserRoleAllowedNetworks? Type420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.JitListAccessResponseOutputItemVariant1UserRoleAllowedNetworksAllowedCidr>? Type421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitListAccessResponseOutputItemVariant1UserRoleAllowedNetworksAllowedCidr? Type422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.JitListAccessResponseOutputItemVariant1UserRoleAllowedNetworksAllowedCidrsV6Item>? Type423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitListAccessResponseOutputItemVariant1UserRoleAllowedNetworksAllowedCidrsV6Item? Type424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitListAccessResponseOutputItemVariant2? Type425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.JitListAccessResponseOutputItemVariant2UserRole>? Type426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitListAccessResponseOutputItemVariant2UserRole? Type427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitListAccessResponseOutputItemVariant2UserRoleAllowedNetworks? Type428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.JitListAccessResponseOutputItemVariant2UserRoleAllowedNetworksAllowedCidr>? Type429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitListAccessResponseOutputItemVariant2UserRoleAllowedNetworksAllowedCidr? Type430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.JitListAccessResponseOutputItemVariant2UserRoleAllowedNetworksAllowedCidrsV6Item>? Type431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.JitListAccessResponseOutputItemVariant2UserRoleAllowedNetworksAllowedCidrsV6Item? Type432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateJitAccessBody? Type433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.UpdateJitAccessBodyRole>? Type434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateJitAccessBodyRole? Type435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateJitAccessBodyRoleAllowedNetworks? Type436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.UpdateJitAccessBodyRoleAllowedNetworksAllowedCidr>? Type437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateJitAccessBodyRoleAllowedNetworksAllowedCidr? Type438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.UpdateJitAccessBodyRoleAllowedNetworksAllowedCidrsV6Item>? Type439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateJitAccessBodyRoleAllowedNetworksAllowedCidrsV6Item? Type440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.InviteExternalUserJitAccessBody? Type441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.InviteExternalUserJitAccessBodyRole>? Type442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.InviteExternalUserJitAccessBodyRole? Type443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.InviteExternalUserJitAccessBodyRoleAllowedNetworks? Type444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.InviteExternalUserJitAccessBodyRoleAllowedNetworksAllowedCidr>? Type445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.InviteExternalUserJitAccessBodyRoleAllowedNetworksAllowedCidr? Type446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.InviteExternalUserJitAccessBodyRoleAllowedNetworksAllowedCidrsV6Item>? Type447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.InviteExternalUserJitAccessBodyRoleAllowedNetworksAllowedCidrsV6Item? Type448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.InviteExternalUserJitResponseOutput? Type449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.InviteExternalUserJitResponseOutputUserRole>? Type450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.InviteExternalUserJitResponseOutputUserRole? Type451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.InviteExternalUserJitResponseOutputUserRoleAllowedNetworks? Type452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.InviteExternalUserJitResponseOutputUserRoleAllowedNetworksAllowedCidr>? Type453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.InviteExternalUserJitResponseOutputUserRoleAllowedNetworksAllowedCidr? Type454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.InviteExternalUserJitResponseOutputUserRoleAllowedNetworksAllowedCidrsV6Item>? Type455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.InviteExternalUserJitResponseOutputUserRoleAllowedNetworksAllowedCidrsV6Item? Type456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.AcceptInviteExternalUserJitAccessBody? Type457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.FunctionResponseOutput? Type458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.FunctionResponseOutputStatus? Type459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1CreateFunctionBody? Type460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.BulkUpdateFunctionBodyItem>? Type461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.BulkUpdateFunctionBodyItem? Type462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.BulkUpdateFunctionBodyItemStatus? Type463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.BulkUpdateFunctionResponseOutput? Type464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.BulkUpdateFunctionResponseOutputFunction>? Type465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.BulkUpdateFunctionResponseOutputFunction? Type466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.BulkUpdateFunctionResponseOutputFunctionStatus? Type467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.FunctionDeployBody? Type468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<byte[]>? Type469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.FunctionDeployBodyMetadata? Type471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DeployFunctionResponseOutput? Type472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DeployFunctionResponseOutputStatus? Type473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.FunctionSlugResponseOutput? Type474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.FunctionSlugResponseOutputStatus? Type475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.StreamableFile? Type476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1UpdateFunctionBodyJson? Type477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1StorageBucketResponseOutput? Type478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DiskResponseOutput? Type479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.AnyOf<global::Supabase.DiskResponseOutputAttributesVariant1, global::Supabase.DiskResponseOutputAttributesVariant2>? Type480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DiskResponseOutputAttributesVariant1? Type481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DiskResponseOutputAttributesVariant1Type? Type482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DiskResponseOutputAttributesVariant2? Type483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DiskResponseOutputAttributesVariant2Type? Type484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DiskRequestBody? Type485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OneOf<global::Supabase.DiskRequestBodyAttributesVariant1, global::Supabase.DiskRequestBodyAttributesVariant2>? Type486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DiskRequestBodyAttributesVariant1? Type487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DiskRequestBodyAttributesVariant1Type? Type488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DiskRequestBodyAttributesVariant2? Type489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DiskRequestBodyAttributesVariant2Type? Type490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DiskUtilMetricsResponseOutput? Type491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DiskUtilMetricsResponseOutputMetrics? Type492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DiskAutoscaleConfigOutput? Type493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.StorageConfigResponseOutput? Type494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.StorageConfigResponseOutputFeatures? Type495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.StorageConfigResponseOutputFeaturesImageTransformation? Type496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.StorageConfigResponseOutputFeaturesS3Protocol? Type497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.StorageConfigResponseOutputFeaturesPurgeCache? Type498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.StorageConfigResponseOutputFeaturesIcebergCatalog? Type499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.StorageConfigResponseOutputFeaturesVectorBuckets? Type500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.StorageConfigResponseOutputCapabilities? Type501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.StorageConfigResponseOutputExternal? Type502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.StorageConfigResponseOutputExternalUpstreamTarget? Type503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateStorageConfigBody? Type504 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateStorageConfigBodyFeatures? Type505 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateStorageConfigBodyFeaturesImageTransformation? Type506 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateStorageConfigBodyFeaturesS3Protocol? Type507 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateStorageConfigBodyFeaturesPurgeCache? Type508 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateStorageConfigBodyFeaturesIcebergCatalog? Type509 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateStorageConfigBodyFeaturesVectorBuckets? Type510 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateStorageConfigBodyExternal? Type511 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateStorageConfigBodyExternalUpstreamTarget? Type512 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1PgbouncerConfigResponseOutput? Type513 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1PgbouncerConfigResponseOutputPoolMode? Type514 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SupavisorConfigResponseOutput? Type515 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SupavisorConfigResponseOutputDatabaseType? Type516 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.SupavisorConfigResponseOutputPoolMode? Type517 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateSupavisorConfigBody? Type518 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateSupavisorConfigBodyPoolMode? Type519 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateSupavisorConfigResponseOutput? Type520 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.PostgresConfigResponseOutput? Type521 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.PostgresConfigResponseOutputSessionReplicationRole? Type522 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdatePostgresConfigBody? Type523 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdatePostgresConfigBodySessionReplicationRole? Type524 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.RealtimeConfigResponseOutput? Type525 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateRealtimeConfigBody? Type526 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateProviderBody? Type527 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateProviderBodyType? Type528 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateProviderBodyAttributeMapping? Type529 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Supabase.CreateProviderBodyAttributeMappingKeys2>? Type530 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateProviderBodyAttributeMappingKeys2? Type531 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.AnyOf<object, double?, string, bool?>? Type532 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateProviderBodyNameIdFormat? Type533 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateProviderResponseOutput? Type534 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.CreateProviderResponseOutputDomain>? Type535 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateProviderResponseOutputDomain? Type536 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateProviderResponseOutputSaml? Type537 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateProviderResponseOutputSamlAttributeMapping? Type538 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Supabase.CreateProviderResponseOutputSamlAttributeMappingKeys2>? Type539 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateProviderResponseOutputSamlAttributeMappingKeys2? Type540 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.CreateProviderResponseOutputSamlNameIdFormat? Type541 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProvidersResponseOutput? Type542 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.ListProvidersResponseOutputItem>? Type543 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProvidersResponseOutputItem? Type544 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.ListProvidersResponseOutputItemDomain>? Type545 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProvidersResponseOutputItemDomain? Type546 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProvidersResponseOutputItemSaml? Type547 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProvidersResponseOutputItemSamlAttributeMapping? Type548 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Supabase.ListProvidersResponseOutputItemSamlAttributeMappingKeys2>? Type549 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProvidersResponseOutputItemSamlAttributeMappingKeys2? Type550 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.ListProvidersResponseOutputItemSamlNameIdFormat? Type551 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.GetProviderResponseOutput? Type552 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.GetProviderResponseOutputDomain>? Type553 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.GetProviderResponseOutputDomain? Type554 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.GetProviderResponseOutputSaml? Type555 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.GetProviderResponseOutputSamlAttributeMapping? Type556 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Supabase.GetProviderResponseOutputSamlAttributeMappingKeys2>? Type557 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.GetProviderResponseOutputSamlAttributeMappingKeys2? Type558 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.GetProviderResponseOutputSamlNameIdFormat? Type559 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateProviderBody? Type560 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateProviderBodyAttributeMapping? Type561 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Supabase.UpdateProviderBodyAttributeMappingKeys2>? Type562 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateProviderBodyAttributeMappingKeys2? Type563 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateProviderBodyNameIdFormat? Type564 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateProviderResponseOutput? Type565 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.UpdateProviderResponseOutputDomain>? Type566 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateProviderResponseOutputDomain? Type567 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateProviderResponseOutputSaml? Type568 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateProviderResponseOutputSamlAttributeMapping? Type569 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Supabase.UpdateProviderResponseOutputSamlAttributeMappingKeys2>? Type570 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateProviderResponseOutputSamlAttributeMappingKeys2? Type571 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.UpdateProviderResponseOutputSamlNameIdFormat? Type572 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DeleteProviderResponseOutput? Type573 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.DeleteProviderResponseOutputDomain>? Type574 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DeleteProviderResponseOutputDomain? Type575 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DeleteProviderResponseOutputSaml? Type576 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DeleteProviderResponseOutputSamlAttributeMapping? Type577 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Supabase.DeleteProviderResponseOutputSamlAttributeMappingKeys2>? Type578 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DeleteProviderResponseOutputSamlAttributeMappingKeys2? Type579 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.DeleteProviderResponseOutputSamlNameIdFormat? Type580 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1BackupsResponseOutput? Type581 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.V1BackupsResponseOutputBackup>? Type582 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1BackupsResponseOutputBackup? Type583 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1BackupsResponseOutputBackupStatus? Type584 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1BackupsResponseOutputPhysicalBackupData? Type585 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1RestorePitrBody? Type586 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1RestorePointPostBody? Type587 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1RestorePointResponse? Type588 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1RestorePointResponseStatus? Type589 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1RestoreBackupBody? Type590 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1BackupScheduleResponseOutput? Type591 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1UpdateBackupScheduleBody? Type592 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1UndoBody? Type593 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ListEntitlementsResponseOutput? Type594 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.V1ListEntitlementsResponseOutputEntitlement>? Type595 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ListEntitlementsResponseOutputEntitlement? Type596 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ListEntitlementsResponseOutputEntitlementFeature? Type597 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ListEntitlementsResponseOutputEntitlementFeatureKey? Type598 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ListEntitlementsResponseOutputEntitlementFeatureType? Type599 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ListEntitlementsResponseOutputEntitlementType? Type600 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ListEntitlementsResponseOutputEntitlementConfigVariant1? Type601 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ListEntitlementsResponseOutputEntitlementConfigVariant2? Type602 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ListEntitlementsResponseOutputEntitlementConfigVariant3? Type603 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1OrganizationMemberResponseOutput? Type604 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1OrganizationSlugResponseOutput? Type605 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1OrganizationSlugResponseOutputPlan? Type606 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.V1OrganizationSlugResponseOutputOptInTag>? Type607 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1OrganizationSlugResponseOutputOptInTag? Type608 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.V1OrganizationSlugResponseOutputAllowedReleaseChannel>? Type609 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1OrganizationSlugResponseOutputAllowedReleaseChannel? Type610 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OrganizationProjectClaimResponseOutput? Type611 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OrganizationProjectClaimResponseOutputProject? Type612 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OrganizationProjectClaimResponseOutputPreview? Type613 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.OrganizationProjectClaimResponseOutputPreviewWarning>? Type614 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OrganizationProjectClaimResponseOutputPreviewWarning? Type615 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.OrganizationProjectClaimResponseOutputPreviewError>? Type616 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OrganizationProjectClaimResponseOutputPreviewError? Type617 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.OrganizationProjectClaimResponseOutputPreviewInfoItem>? Type618 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OrganizationProjectClaimResponseOutputPreviewInfoItem? Type619 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.OrganizationProjectClaimResponseOutputPreviewMembersExceedingFreeProjectLimitItem>? Type620 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OrganizationProjectClaimResponseOutputPreviewMembersExceedingFreeProjectLimitItem? Type621 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OrganizationProjectClaimResponseOutputPreviewSourceSubscriptionPlan? Type622 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OrganizationProjectClaimResponseOutputPreviewTargetSubscriptionPlan? Type623 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OrganizationProjectsResponseOutput? Type624 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.OrganizationProjectsResponseOutputProject>? Type625 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OrganizationProjectsResponseOutputProject? Type626 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OrganizationProjectsResponseOutputProjectStatus? Type627 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.OrganizationProjectsResponseOutputProjectDatabase>? Type628 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OrganizationProjectsResponseOutputProjectDatabase? Type629 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OrganizationProjectsResponseOutputProjectDatabaseInfraComputeSize? Type630 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OrganizationProjectsResponseOutputProjectDatabaseStatus? Type631 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OrganizationProjectsResponseOutputProjectDatabaseType? Type632 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OrganizationProjectsResponseOutputProjectDatabaseDiskType? Type633 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OrganizationProjectsResponseOutputPagination? Type634 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.AnyOf<string, global::System.Guid?>? Type635 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetAvailableRegionsContinent? Type636 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetAvailableRegionsDesiredInstanceSize? Type637 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1AuthorizeUserResponseType? Type638 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1AuthorizeUserCodeChallengeMethod? Type639 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1AuthorizeUserTargetFlow? Type640 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1AuthorizeUserIdpHint? Type641 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1OauthAuthorizeProjectClaimResponseType? Type642 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1OauthAuthorizeProjectClaimCodeChallengeMethod? Type643 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ListAllSnippetsSortBy? Type644 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1ListAllSnippetsSortOrder? Type645 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.AnyOf<string, global::System.Collections.Generic.IList<global::Supabase.V1GetServicesHealthServicesVariant2Item>>? Type646 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.V1GetServicesHealthServicesVariant2Item>? Type647 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetServicesHealthServicesVariant2Item? Type648 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1RemoveProjectAddonAddonVariantVariant1? Type649 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1RemoveProjectAddonAddonVariantVariant2? Type650 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1RemoveProjectAddonAddonVariantVariant3? Type651 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1RemoveProjectAddonAddonVariantVariant4? Type652 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetSecurityAdvisorsLintType? Type653 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetProjectUsageApiCountInterval? Type654 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetProjectFunctionCombinedStatsInterval? Type655 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetAllProjectsForOrganizationSort? Type656 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.V1ProjectWithDatabaseResponseOutput>? Type657 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.OrganizationResponseV1Output>? Type658 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.ApiKeyResponseOutput>? Type659 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.BranchResponseOutput>? Type660 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OneOf<global::Supabase.V1GetJitAccessConfigResponseVariant1, global::Supabase.V1GetJitAccessConfigResponseVariant2>? Type661 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetJitAccessConfigResponseVariant1? Type662 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetJitAccessConfigResponseVariant1State? Type663 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetJitAccessConfigResponseVariant2? Type664 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1GetJitAccessConfigResponseVariant2UnavailableReason? Type665 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.OneOf<global::Supabase.V1UpdateJitAccessConfigResponseVariant1, global::Supabase.V1UpdateJitAccessConfigResponseVariant2>? Type666 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1UpdateJitAccessConfigResponseVariant1? Type667 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1UpdateJitAccessConfigResponseVariant1State? Type668 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1UpdateJitAccessConfigResponseVariant2? Type669 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.V1UpdateJitAccessConfigResponseVariant2UnavailableReason? Type670 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.SecretResponseOutput>? Type671 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.V1ServiceHealthResponseOutput>? Type672 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.ThirdPartyAuthOutput>? Type673 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.FunctionResponseOutput>? Type674 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.V1StorageBucketResponseOutput>? Type675 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.SupavisorConfigResponseOutput>? Type676 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Supabase.V1OrganizationMemberResponseOutput>? Type677 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.RegionsInfoV1OutputRecommendationsSpecificItem>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.RegionsInfoV1OutputAllSmartGroupItem>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.RegionsInfoV1OutputAllSpecificItem>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.SnippetListOutputDataItem>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.ListActionRunResponseOutputItem>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.ListActionRunResponseOutputItemRunStep>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.ActionRunResponseOutputRunStep>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.ActionRunApiError>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.JsonValueOutput?>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.UpdateCustomHostnameResponseOutputDataResultSslValidationRecord>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.UpdateCustomHostnameResponseOutputDataResultSslValidationError>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.NetworkBanResponseEnrichedOutputBannedIpv4Addresse>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.NetworkRestrictionsV2ResponseOutputConfigDbAllowedCidr>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.NetworkRestrictionsV2ResponseOutputOldConfigDbAllowedCidr>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.CreateSecretBodyItem>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.ProjectUpgradeEligibilityResponseOutputTargetUpgradeVersion>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.CreateSigningKeyBodyPrivateJwkVariant1KeyOp>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.CreateSigningKeyBodyPrivateJwkVariant2KeyOp>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.CreateSigningKeyBodyPrivateJwkVariant3KeyOp>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.CreateSigningKeyBodyPrivateJwkVariant4KeyOp>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.SigningKeysResponseOutputKey>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.GetProjectAvailableRestoreVersionsResponseOutputAvailableVersion>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.ListProjectAddonsResponseOutputSelectedAddon>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.ListProjectAddonsResponseOutputAvailableAddon>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.ListProjectAddonsResponseOutputAvailableAddonVariant>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.V1ProjectAdvisorsResponseOutputLint>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.V1ProjectAdvisorsResponseOutputLintCategorie>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<double>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.AnalyticsResponseOutputErrorError>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.V1GetUsageApiCountResponseOutputResultItem>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.V1GetUsageApiCountResponseOutputErrorError>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.V1GetUsageApiRequestsCountResponseOutputResultItem>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.V1GetUsageApiRequestsCountResponseOutputErrorError>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.V1ListMigrationsResponseOutputItem>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.GetProjectDbMetadataResponseOutputDatabase>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.GetProjectDbMetadataResponseOutputDatabaseSchema>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.JitAccessResponseOutputUserRole>? ListType38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.JitAccessResponseOutputUserRoleAllowedNetworksAllowedCidr>? ListType39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.JitAccessResponseOutputUserRoleAllowedNetworksAllowedCidrsV6Item>? ListType40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.JitAuthorizeAccessResponseOutputUserRoleAllowedNetworksAllowedCidr>? ListType41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.JitAuthorizeAccessResponseOutputUserRoleAllowedNetworksAllowedCidrsV6Item>? ListType42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.AnyOf<global::Supabase.JitListAccessResponseOutputItemVariant1, global::Supabase.JitListAccessResponseOutputItemVariant2>>? ListType43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.JitListAccessResponseOutputItemVariant1UserRole>? ListType44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.JitListAccessResponseOutputItemVariant1UserRoleAllowedNetworksAllowedCidr>? ListType45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.JitListAccessResponseOutputItemVariant1UserRoleAllowedNetworksAllowedCidrsV6Item>? ListType46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.JitListAccessResponseOutputItemVariant2UserRole>? ListType47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.JitListAccessResponseOutputItemVariant2UserRoleAllowedNetworksAllowedCidr>? ListType48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.JitListAccessResponseOutputItemVariant2UserRoleAllowedNetworksAllowedCidrsV6Item>? ListType49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.UpdateJitAccessBodyRole>? ListType50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.UpdateJitAccessBodyRoleAllowedNetworksAllowedCidr>? ListType51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.UpdateJitAccessBodyRoleAllowedNetworksAllowedCidrsV6Item>? ListType52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.InviteExternalUserJitAccessBodyRole>? ListType53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.InviteExternalUserJitAccessBodyRoleAllowedNetworksAllowedCidr>? ListType54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.InviteExternalUserJitAccessBodyRoleAllowedNetworksAllowedCidrsV6Item>? ListType55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.InviteExternalUserJitResponseOutputUserRole>? ListType56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.InviteExternalUserJitResponseOutputUserRoleAllowedNetworksAllowedCidr>? ListType57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.InviteExternalUserJitResponseOutputUserRoleAllowedNetworksAllowedCidrsV6Item>? ListType58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.BulkUpdateFunctionBodyItem>? ListType59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.BulkUpdateFunctionResponseOutputFunction>? ListType60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<byte[]>? ListType61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.CreateProviderResponseOutputDomain>? ListType62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.ListProvidersResponseOutputItem>? ListType63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.ListProvidersResponseOutputItemDomain>? ListType64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.GetProviderResponseOutputDomain>? ListType65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.UpdateProviderResponseOutputDomain>? ListType66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.DeleteProviderResponseOutputDomain>? ListType67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.V1BackupsResponseOutputBackup>? ListType68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.V1ListEntitlementsResponseOutputEntitlement>? ListType69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.V1OrganizationSlugResponseOutputOptInTag>? ListType70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.V1OrganizationSlugResponseOutputAllowedReleaseChannel>? ListType71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.OrganizationProjectClaimResponseOutputPreviewWarning>? ListType72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.OrganizationProjectClaimResponseOutputPreviewError>? ListType73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.OrganizationProjectClaimResponseOutputPreviewInfoItem>? ListType74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.OrganizationProjectClaimResponseOutputPreviewMembersExceedingFreeProjectLimitItem>? ListType75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.OrganizationProjectsResponseOutputProject>? ListType76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.OrganizationProjectsResponseOutputProjectDatabase>? ListType77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Supabase.AnyOf<string, global::System.Collections.Generic.List<global::Supabase.V1GetServicesHealthServicesVariant2Item>>? ListType78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.V1GetServicesHealthServicesVariant2Item>? ListType79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.V1ProjectWithDatabaseResponseOutput>? ListType80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.OrganizationResponseV1Output>? ListType81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.ApiKeyResponseOutput>? ListType82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.BranchResponseOutput>? ListType83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.SecretResponseOutput>? ListType84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.V1ServiceHealthResponseOutput>? ListType85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.ThirdPartyAuthOutput>? ListType86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.FunctionResponseOutput>? ListType87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.V1StorageBucketResponseOutput>? ListType88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.SupavisorConfigResponseOutput>? ListType89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Supabase.V1OrganizationMemberResponseOutput>? ListType90 { get; set; }
    }
}