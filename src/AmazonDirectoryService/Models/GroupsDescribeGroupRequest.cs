using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record GroupsDescribeGroupRequest
{
    /// <summary>
    /// The domain name that's associated with the group. This parameter is optional, so you can return groups outside of your Managed Microsoft AD domain. When no value is defined, only your Managed Microsoft AD groups are returned. This value is case insensitive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Realm")]
    public string? Realm { get; init; }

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
    /// One or more attributes to be returned for the group. For a list of supported attributes, see Directory Service Data Attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OtherAttributes")]
    public IReadOnlyList<string>? OtherAttributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GroupsDescribeGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Realm.ValueEquals(other.Realm)
            && SamAccountName.ValueEquals(other.SamAccountName)
            && OtherAttributes.ValueEquals(other.OtherAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Realm);
        hash.AddValue(SamAccountName);
        hash.AddValue(OtherAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
