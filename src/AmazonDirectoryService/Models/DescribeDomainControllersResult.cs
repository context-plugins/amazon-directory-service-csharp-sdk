using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record DescribeDomainControllersResult
{
    /// <summary>
    /// List of the DomainController objects that were retrieved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainControllers")]
    public IReadOnlyList<DomainController>? DomainControllers { get; init; }

    /// <summary>
    /// If not null, more results are available. Pass this value for the NextToken parameter in a subsequent call to DescribeDomainControllers retrieve the next set of items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeDomainControllersResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainControllers.ValueEquals(other.DomainControllers)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainControllers);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
