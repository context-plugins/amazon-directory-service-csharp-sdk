using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record DescribeEventTopicsResult
{
    /// <summary>
    /// A list of Amazon SNS topic names that receive status messages from the specified Directory ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventTopics")]
    public IReadOnlyList<EventTopic>? EventTopics { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeEventTopicsResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventTopics.ValueEquals(other.EventTopics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventTopics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
