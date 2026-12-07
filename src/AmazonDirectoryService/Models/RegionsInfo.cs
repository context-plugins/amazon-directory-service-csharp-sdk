using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record RegionsInfo
{
    /// <summary>
    /// The Region where the Managed Microsoft AD directory was originally created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimaryRegion")]
    public string? PrimaryRegion { get; init; }

    /// <summary>
    /// Lists the Regions where the directory has been replicated, excluding the primary Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalRegions")]
    public IReadOnlyList<string>? AdditionalRegions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RegionsInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PrimaryRegion.ValueEquals(other.PrimaryRegion)
            && AdditionalRegions.ValueEquals(other.AdditionalRegions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PrimaryRegion);
        hash.AddValue(AdditionalRegions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
