using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record Group
{
    /// <summary>
    /// The unique security identifier (SID) of the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SID")]
    public string? Sid { get; init; }

    /// <summary>
    /// The name of the group.
    /// </summary>
    [JsonPropertyName("SAMAccountName")]
    public required string SamAccountName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The distinguished name of the object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DistinguishedName")]
    public string? DistinguishedName { get; init; }

    /// <summary>
    /// The AD group type. For details, see Active Directory security group type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupType")]
    public GroupType? GroupType { get; init; }

    /// <summary>
    /// The scope of the AD group. For details, see Active Directory security groups
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupScope")]
    public GroupScopeGroup? GroupScope { get; init; }

    /// <summary>
    /// An expression of one or more attributes, data types, and the values of a group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OtherAttributes")]
    public IReadOnlyDictionary<string, AttributeValue>? OtherAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Group? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Sid.ValueEquals(other.Sid)
            && SamAccountName.ValueEquals(other.SamAccountName)
            && DistinguishedName.ValueEquals(other.DistinguishedName)
            && GroupType.ValueEquals(other.GroupType)
            && GroupScope.ValueEquals(other.GroupScope)
            && OtherAttributes.ValueEquals(other.OtherAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Sid);
        hash.AddValue(SamAccountName);
        hash.AddValue(DistinguishedName);
        hash.AddValue(GroupType);
        hash.AddValue(GroupScope);
        hash.AddValue(OtherAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
