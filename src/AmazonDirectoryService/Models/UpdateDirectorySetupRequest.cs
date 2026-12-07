using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record UpdateDirectorySetupRequest
{
    /// <summary>
    /// The identifier of the directory to update.
    /// </summary>
    [JsonPropertyName("DirectoryId")]
    public required string DirectoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of update to perform on the directory.
    /// </summary>
    [JsonPropertyName("UpdateType")]
    public required UpdateTypeUpdateDirectorySetupRequest UpdateType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OSUpdateSettings")]
    public OsUpdateSettings? OsUpdateSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectorySizeUpdateSettings")]
    public DirectorySizeUpdateSettings? DirectorySizeUpdateSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkUpdateSettings")]
    public NetworkUpdateSettings? NetworkUpdateSettings { get; init; }

    /// <summary>
    /// Specifies whether to create a directory snapshot before performing the update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateSnapshotBeforeUpdate")]
    public bool? CreateSnapshotBeforeUpdate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
