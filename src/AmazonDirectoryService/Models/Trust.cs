using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record Trust
{
    /// <summary>
    /// The Directory ID of the Amazon Web Services directory involved in the trust relationship.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectoryId")]
    public string? DirectoryId { get; init; }

    /// <summary>
    /// The unique ID of the trust relationship.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrustId")]
    public string? TrustId { get; init; }

    /// <summary>
    /// The Fully Qualified Domain Name (FQDN) of the external domain involved in the trust relationship.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoteDomainName")]
    public string? RemoteDomainName { get; init; }

    /// <summary>
    /// The trust relationship type. Forest is the default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrustType")]
    public TrustType? TrustType { get; init; }

    /// <summary>
    /// The trust relationship direction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrustDirection")]
    public TrustDirectionTrust? TrustDirection { get; init; }

    /// <summary>
    /// The trust relationship state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrustState")]
    public TrustState? TrustState { get; init; }

    /// <summary>
    /// The date and time that the trust relationship was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedDateTime")]
    public DateTimeOffset? CreatedDateTime { get; init; }

    /// <summary>
    /// The date and time that the trust relationship was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedDateTime")]
    public DateTimeOffset? LastUpdatedDateTime { get; init; }

    /// <summary>
    /// The date and time that the TrustState was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateLastUpdatedDateTime")]
    public DateTimeOffset? StateLastUpdatedDateTime { get; init; }

    /// <summary>
    /// The reason for the TrustState.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrustStateReason")]
    public string? TrustStateReason { get; init; }

    /// <summary>
    /// Current state of selective authentication for the trust.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelectiveAuth")]
    public SelectiveAuthTrust? SelectiveAuth { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
