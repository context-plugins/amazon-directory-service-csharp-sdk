using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record Computer
{
    /// <summary>
    /// The identifier of the computer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComputerId")]
    public string? ComputerId { get; init; }

    /// <summary>
    /// The computer name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComputerName")]
    public string? ComputerName { get; init; }

    /// <summary>
    /// An array of Attribute objects containing the LDAP attributes that belong to the computer account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComputerAttributes")]
    public IReadOnlyList<AttributeModel>? ComputerAttributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Computer? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ComputerId.ValueEquals(other.ComputerId)
            && ComputerName.ValueEquals(other.ComputerName)
            && ComputerAttributes.ValueEquals(other.ComputerAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ComputerId);
        hash.AddValue(ComputerName);
        hash.AddValue(ComputerAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
