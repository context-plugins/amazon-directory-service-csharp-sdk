using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record DescribeAdAssessmentRequest
{
    /// <summary>
    /// The identifier of the directory assessment to describe.
    /// </summary>
    [JsonPropertyName("AssessmentId")]
    public required string AssessmentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
