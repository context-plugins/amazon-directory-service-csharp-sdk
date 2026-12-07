using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record DescribeUserResult
{
    /// <summary>
    /// The identifier (ID) of the directory that's associated with the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectoryId")]
    public string? DirectoryId { get; init; }

    /// <summary>
    /// The domain name that's associated with the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Realm")]
    public string? Realm { get; init; }

    /// <summary>
    /// The unique security identifier (SID) of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SID")]
    public string? Sid { get; init; }

    /// <summary>
    /// The name of the user.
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
    /// The UPN that is an Internet-style login name for a user and is based on the Internet standard RFC 822. The UPN is shorter than the distinguished name and easier to remember.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserPrincipalName")]
    public string? UserPrincipalName { get; init; }

    /// <summary>
    /// The email address of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmailAddress")]
    public string? EmailAddress { get; init; }

    /// <summary>
    /// The first name of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GivenName")]
    public string? GivenName { get; init; }

    /// <summary>
    /// The last name of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Surname")]
    public string? Surname { get; init; }

    /// <summary>
    /// Indicates whether the user account is active.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// The attribute values that are returned for the attribute names that are included in the request. Attribute names are case insensitive.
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

    public virtual bool Equals(DescribeUserResult? other)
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
            && UserPrincipalName.ValueEquals(other.UserPrincipalName)
            && EmailAddress.ValueEquals(other.EmailAddress)
            && GivenName.ValueEquals(other.GivenName)
            && Surname.ValueEquals(other.Surname)
            && Enabled.ValueEquals(other.Enabled)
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
        hash.AddValue(UserPrincipalName);
        hash.AddValue(EmailAddress);
        hash.AddValue(GivenName);
        hash.AddValue(Surname);
        hash.AddValue(Enabled);
        hash.AddValue(OtherAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
