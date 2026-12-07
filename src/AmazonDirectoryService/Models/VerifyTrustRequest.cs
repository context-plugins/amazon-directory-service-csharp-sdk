using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record VerifyTrustRequest
{
    /// <summary>
    /// The unique Trust ID of the trust relationship to verify.
    /// </summary>
    [JsonPropertyName("TrustId")]
    public required string TrustId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
