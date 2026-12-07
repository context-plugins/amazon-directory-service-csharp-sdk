using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record UsersUpdateUserRequest
{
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
    /// An expression that defines one or more attribute names with the data type and value of each attribute. A key is an attribute name, and the value is a list of maps. For a list of supported attributes, see Directory Service Data Attributes. Attribute names are case insensitive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OtherAttributes")]
    public IReadOnlyDictionary<string, AttributeValue>? OtherAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The type of update to be performed. If no value exists for the attribute, use ADD. Otherwise, use REPLACE to change an attribute value or REMOVE to clear the attribute value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateType")]
    public UpdateTypeAwsDirectoryServiceGroupsApi? UpdateType { get; init; }

    /// <summary>
    /// A unique and case-sensitive identifier that you provide to make sure the idempotency of the request, so multiple identical calls have the same effect as one single call. A client token is valid for 8 hours after the first request that uses it completes. After 8 hours, any request with the same client token is treated as a new request. If the request succeeds, any future uses of that token will be idempotent for another 8 hours. If you submit a request with the same client token but change one of the other parameters within the 8-hour idempotency window, Directory Service Data returns an Confli
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UsersUpdateUserRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SamAccountName.ValueEquals(other.SamAccountName)
            && EmailAddress.ValueEquals(other.EmailAddress)
            && GivenName.ValueEquals(other.GivenName)
            && Surname.ValueEquals(other.Surname)
            && OtherAttributes.ValueEquals(other.OtherAttributes)
            && UpdateType.ValueEquals(other.UpdateType)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SamAccountName);
        hash.AddValue(EmailAddress);
        hash.AddValue(GivenName);
        hash.AddValue(Surname);
        hash.AddValue(OtherAttributes);
        hash.AddValue(UpdateType);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
