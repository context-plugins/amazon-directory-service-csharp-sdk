using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record SettingEntry
{
    /// <summary>
    /// The type, or category, of a directory setting. Similar settings have the same type. For example, Protocol, Cipher, or Certificate-Based Authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    /// <summary>
    /// The name of the directory setting. For example: TLS_1_0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The valid range of values for the directory setting. These values depend on the DataType of your directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedValues")]
    public string? AllowedValues { get; init; }

    /// <summary>
    /// The value of the directory setting that is applied to the directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppliedValue")]
    public string? AppliedValue { get; init; }

    /// <summary>
    /// The value that was last requested for the directory setting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedValue")]
    public string? RequestedValue { get; init; }

    /// <summary>
    /// The overall status of the request to update the directory setting request. If the directory setting is deployed in more than one region, and the request fails in any region, the overall status is Failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestStatus")]
    public RequestStatus? RequestStatus { get; init; }

    /// <summary>
    /// Details about the status of the request to update the directory setting. If the directory setting is deployed in more than one region, status is returned for the request in each region where the setting is deployed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestDetailedStatus")]
    public IReadOnlyDictionary<string, RequestDetailedStatus>? RequestDetailedStatus
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The last status message for the directory status request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestStatusMessage")]
    public string? RequestStatusMessage { get; init; }

    /// <summary>
    /// The date and time when the directory setting was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedDateTime")]
    public DateTimeOffset? LastUpdatedDateTime { get; init; }

    /// <summary>
    /// The date and time when the request to update a directory setting was last submitted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastRequestedDateTime")]
    public DateTimeOffset? LastRequestedDateTime { get; init; }

    /// <summary>
    /// The data type of a directory setting. This is used to define the AllowedValues of a setting. For example a data type can be Boolean, DurationInSeconds, or Enum.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataType")]
    public string? DataType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SettingEntry? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Name.ValueEquals(other.Name)
            && AllowedValues.ValueEquals(other.AllowedValues)
            && AppliedValue.ValueEquals(other.AppliedValue)
            && RequestedValue.ValueEquals(other.RequestedValue)
            && RequestStatus.ValueEquals(other.RequestStatus)
            && RequestDetailedStatus.ValueEquals(other.RequestDetailedStatus)
            && RequestStatusMessage.ValueEquals(other.RequestStatusMessage)
            && LastUpdatedDateTime.ValueEquals(other.LastUpdatedDateTime)
            && LastRequestedDateTime.ValueEquals(other.LastRequestedDateTime)
            && DataType.ValueEquals(other.DataType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Name);
        hash.AddValue(AllowedValues);
        hash.AddValue(AppliedValue);
        hash.AddValue(RequestedValue);
        hash.AddValue(RequestStatus);
        hash.AddValue(RequestDetailedStatus);
        hash.AddValue(RequestStatusMessage);
        hash.AddValue(LastUpdatedDateTime);
        hash.AddValue(LastRequestedDateTime);
        hash.AddValue(DataType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
