using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record DirectoryLimits
{
    /// <summary>
    /// The maximum number of cloud directories allowed in the Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudOnlyDirectoriesLimit")]
    public int? CloudOnlyDirectoriesLimit { get; init; }

    /// <summary>
    /// The current number of cloud directories in the Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudOnlyDirectoriesCurrentCount")]
    public int? CloudOnlyDirectoriesCurrentCount { get; init; }

    /// <summary>
    /// Indicates if the cloud directory limit has been reached.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudOnlyDirectoriesLimitReached")]
    public bool? CloudOnlyDirectoriesLimitReached { get; init; }

    /// <summary>
    /// The maximum number of Managed Microsoft AD directories allowed in the region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudOnlyMicrosoftADLimit")]
    public int? CloudOnlyMicrosoftAdLimit { get; init; }

    /// <summary>
    /// The current number of Managed Microsoft AD directories in the region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudOnlyMicrosoftADCurrentCount")]
    public int? CloudOnlyMicrosoftAdCurrentCount { get; init; }

    /// <summary>
    /// Indicates if the Managed Microsoft AD directory limit has been reached.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CloudOnlyMicrosoftADLimitReached")]
    public bool? CloudOnlyMicrosoftAdLimitReached { get; init; }

    /// <summary>
    /// The maximum number of connected directories allowed in the Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectedDirectoriesLimit")]
    public int? ConnectedDirectoriesLimit { get; init; }

    /// <summary>
    /// The current number of connected directories in the Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectedDirectoriesCurrentCount")]
    public int? ConnectedDirectoriesCurrentCount { get; init; }

    /// <summary>
    /// Indicates if the connected directory limit has been reached.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectedDirectoriesLimitReached")]
    public bool? ConnectedDirectoriesLimitReached { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
