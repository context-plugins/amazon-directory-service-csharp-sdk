using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record DescribeGroupResult
{
    /// <summary>
    /// The identifier (ID) of the directory that's associated with the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectoryId")]
    public string? DirectoryId { get; init; }

    /// <summary>
    /// The domain name that's associated with the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Realm")]
    public string? Realm { get; init; }

    /// <summary>
    /// The unique security identifier (SID) of the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SID")]
    public string? Sid { get; init; }

    /// <summary>
    /// The name of the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SAMAccountName")]
    public string? SamAccountName { get; init; }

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
    /// The scope of the AD group. For details, see Active Directory security groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupScope")]
    public GroupScope? GroupScope { get; init; }

    /// <summary>
    /// The attribute values that are returned for the attribute names that are included in the request.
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

    public virtual bool Equals(DescribeGroupResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DirectoryId.ValueEquals(other.DirectoryId)
            && Realm.ValueEquals(other.Realm)
            && Sid.ValueEquals(other.Sid)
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
        hash.AddValue(DirectoryId);
        hash.AddValue(Realm);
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
