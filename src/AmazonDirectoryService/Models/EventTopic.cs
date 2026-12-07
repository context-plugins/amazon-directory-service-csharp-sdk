using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record EventTopic
{
    /// <summary>
    /// The Directory ID of an Directory Service directory that will publish status messages to an Amazon SNS topic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectoryId")]
    public string? DirectoryId { get; init; }

    /// <summary>
    /// The name of an Amazon SNS topic the receives status messages from the directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TopicName")]
    public string? TopicName { get; init; }

    /// <summary>
    /// The Amazon SNS topic ARN (Amazon Resource Name).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TopicArn")]
    public string? TopicArn { get; init; }

    /// <summary>
    /// The date and time of when you associated your directory with the Amazon SNS topic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedDateTime")]
    public DateTimeOffset? CreatedDateTime { get; init; }

    /// <summary>
    /// The topic registration status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusEventTopic? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
