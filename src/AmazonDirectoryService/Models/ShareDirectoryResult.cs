using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record ShareDirectoryResult
{
    /// <summary>
    /// Identifier of the directory that is stored in the directory consumer account that is shared from the specified directory (DirectoryId).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SharedDirectoryId")]
    public string? SharedDirectoryId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
