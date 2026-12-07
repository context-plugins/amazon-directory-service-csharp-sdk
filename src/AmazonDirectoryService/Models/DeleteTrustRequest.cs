using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record DeleteTrustRequest
{
    /// <summary>
    /// The Trust ID of the trust relationship to be deleted.
    /// </summary>
    [JsonPropertyName("TrustId")]
    public required string TrustId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Delete a conditional forwarder as part of a DeleteTrustRequest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeleteAssociatedConditionalForwarder")]
    public bool? DeleteAssociatedConditionalForwarder { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
