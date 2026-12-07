using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record SnapshotLimits
{
    /// <summary>
    /// The maximum number of manual snapshots allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManualSnapshotsLimit")]
    public int? ManualSnapshotsLimit { get; init; }

    /// <summary>
    /// The current number of manual snapshots of the directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManualSnapshotsCurrentCount")]
    public int? ManualSnapshotsCurrentCount { get; init; }

    /// <summary>
    /// Indicates if the manual snapshot limit has been reached.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManualSnapshotsLimitReached")]
    public bool? ManualSnapshotsLimitReached { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
