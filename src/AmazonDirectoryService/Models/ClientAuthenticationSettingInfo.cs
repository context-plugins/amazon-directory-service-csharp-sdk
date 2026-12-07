using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record ClientAuthenticationSettingInfo
{
    /// <summary>
    /// The type of client authentication for the specified directory. If no type is specified, a list of all client authentication types that are supported for the directory is retrieved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeClientAuthenticationSettingInfo? Type { get; init; }

    /// <summary>
    /// Whether the client authentication type is enabled or disabled for the specified directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public Status? Status { get; init; }

    /// <summary>
    /// The date and time when the status of the client authentication type was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedDateTime")]
    public DateTimeOffset? LastUpdatedDateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
