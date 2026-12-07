using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record CreateComputerRequest
{
    /// <summary>
    /// The identifier of the directory in which to create the computer account.
    /// </summary>
    [JsonPropertyName("DirectoryId")]
    public required string DirectoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the computer account.
    /// </summary>
    [JsonPropertyName("ComputerName")]
    public required string ComputerName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A one-time password that is used to join the computer to the directory. You should generate a random, strong password to use for this parameter.
    /// </summary>
    [JsonPropertyName("Password")]
    public required string Password
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The fully-qualified distinguished name of the organizational unit to place the computer account in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationalUnitDistinguishedName")]
    public string? OrganizationalUnitDistinguishedName { get; init; }

    /// <summary>
    /// An array of Attribute objects that contain any LDAP attributes to apply to the computer account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComputerAttributes")]
    public IReadOnlyList<AttributeModel>? ComputerAttributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateComputerRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DirectoryId.ValueEquals(other.DirectoryId)
            && ComputerName.ValueEquals(other.ComputerName)
            && Password.ValueEquals(other.Password)
            && OrganizationalUnitDistinguishedName.ValueEquals(other.OrganizationalUnitDistinguishedName)
            && ComputerAttributes.ValueEquals(other.ComputerAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DirectoryId);
        hash.AddValue(ComputerName);
        hash.AddValue(Password);
        hash.AddValue(OrganizationalUnitDistinguishedName);
        hash.AddValue(ComputerAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
