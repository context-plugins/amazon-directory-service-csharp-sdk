using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record DirectoryConnectSettingsDescription
{
    /// <summary>
    /// The identifier of the VPC that the AD Connector is in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// A list of subnet identifiers in the VPC that the AD Connector is in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    /// <summary>
    /// The user name of the service account in your self-managed directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerUserName")]
    public string? CustomerUserName { get; init; }

    /// <summary>
    /// The security group identifier for the AD Connector directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupId")]
    public string? SecurityGroupId { get; init; }

    /// <summary>
    /// The Availability Zones that the directory is in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZones")]
    public IReadOnlyList<string>? AvailabilityZones { get; init; }

    /// <summary>
    /// The IP addresses of the AD Connector servers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectIps")]
    public IReadOnlyList<string>? ConnectIps { get; init; }

    /// <summary>
    /// The IPv6 addresses of the AD Connector servers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectIpsV6")]
    public IReadOnlyList<string>? ConnectIpsV6 { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DirectoryConnectSettingsDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcId.ValueEquals(other.VpcId)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && CustomerUserName.ValueEquals(other.CustomerUserName)
            && SecurityGroupId.ValueEquals(other.SecurityGroupId)
            && AvailabilityZones.ValueEquals(other.AvailabilityZones)
            && ConnectIps.ValueEquals(other.ConnectIps)
            && ConnectIpsV6.ValueEquals(other.ConnectIpsV6)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcId);
        hash.AddValue(SubnetIds);
        hash.AddValue(CustomerUserName);
        hash.AddValue(SecurityGroupId);
        hash.AddValue(AvailabilityZones);
        hash.AddValue(ConnectIps);
        hash.AddValue(ConnectIpsV6);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
