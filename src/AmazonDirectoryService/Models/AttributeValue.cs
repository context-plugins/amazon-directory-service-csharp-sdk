using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record AttributeValue
{
    /// <summary>
    /// Indicates that the attribute type value is a string. For example: "S": "S Group"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S")]
    public string? S { get; init; }

    /// <summary>
    /// Indicates that the attribute type value is a number. For example: "N": "16"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("N")]
    public int? N { get; init; }

    /// <summary>
    /// Indicates that the attribute type value is a boolean. For example: "BOOL": true
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BOOL")]
    public bool? Bool { get; init; }

    /// <summary>
    /// Indicates that the attribute type value is a string set. For example: "SS": ["sample_service_class/host.sample.com:1234/sample_service_name_1", "sample_service_class/host.sample.com:1234/sample_service_name_2"]
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SS")]
    public IReadOnlyList<string>? Ss { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttributeValue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return S.ValueEquals(other.S)
            && N.ValueEquals(other.N)
            && Bool.ValueEquals(other.Bool)
            && Ss.ValueEquals(other.Ss)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(S);
        hash.AddValue(N);
        hash.AddValue(Bool);
        hash.AddValue(Ss);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
