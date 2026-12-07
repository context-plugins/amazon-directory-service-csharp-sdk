using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record UpdateTrustRequest
{
    /// <summary>
    /// Identifier of the trust relationship.
    /// </summary>
    [JsonPropertyName("TrustId")]
    public required string TrustId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Updates selective authentication for the trust.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelectiveAuth")]
    public SelectiveAuthUpdateTrustRequest? SelectiveAuth { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
