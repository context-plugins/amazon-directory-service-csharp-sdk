using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record User
{
    /// <summary>
    /// The unique security identifier (SID) of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SID")]
    public string? Sid { get; init; }

    /// <summary>
    /// The name of the user.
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
    /// The UPN that is an internet-style login name for a user and based on the internet standard RFC 822. The UPN is shorter than the distinguished name and easier to remember.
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
    /// An expression that includes one or more attributes, data types, and values of a user.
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

    public virtual bool Equals(User? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Sid.ValueEquals(other.Sid)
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
