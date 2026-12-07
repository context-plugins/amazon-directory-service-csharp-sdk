using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record DisableCaEnrollmentPolicyRequest
{
    /// <summary>
    /// The identifier of the directory for which to disable the CA enrollment policy.
    /// </summary>
    [JsonPropertyName("DirectoryId")]
    public required string DirectoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
