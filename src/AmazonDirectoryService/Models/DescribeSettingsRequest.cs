using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record DescribeSettingsRequest
{
    /// <summary>
    /// The identifier of the directory for which to retrieve information.
    /// </summary>
    [JsonPropertyName("DirectoryId")]
    public required string DirectoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the directory settings for which to retrieve information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusDescribeSettingsRequest? Status { get; init; }

    /// <summary>
    /// The DescribeSettingsResult.NextToken value from a previous call to DescribeSettings. Pass null if this is the first call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
