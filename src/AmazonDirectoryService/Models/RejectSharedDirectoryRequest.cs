using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record RejectSharedDirectoryRequest
{
    /// <summary>
    /// Identifier of the shared directory in the directory consumer account. This identifier is different for each directory owner account.
    /// </summary>
    [JsonPropertyName("SharedDirectoryId")]
    public required string SharedDirectoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
