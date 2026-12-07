using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record CreateGroupResult
{
    /// <summary>
    /// The identifier (ID) of the directory that's associated with the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectoryId")]
    public string? DirectoryId { get; init; }

    /// <summary>
    /// The name of the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SAMAccountName")]
    public string? SamAccountName { get; init; }

    /// <summary>
    /// The unique security identifier (SID) of the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SID")]
    public string? Sid { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
