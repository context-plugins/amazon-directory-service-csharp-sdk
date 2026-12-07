using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record DescribeRegionsResult
{
    /// <summary>
    /// List of Region information related to the directory for each replicated Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegionsDescription")]
    public IReadOnlyList<RegionDescription>? RegionsDescription { get; init; }

    /// <summary>
    /// If not null, more results are available. Pass this value for the NextToken parameter in a subsequent call to DescribeRegions to retrieve the next set of items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeRegionsResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RegionsDescription.ValueEquals(other.RegionsDescription)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RegionsDescription);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
