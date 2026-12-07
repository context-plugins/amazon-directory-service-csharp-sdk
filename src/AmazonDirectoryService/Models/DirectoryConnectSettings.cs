using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record DirectoryConnectSettings
{
    /// <summary>
    /// The identifier of the VPC in which the AD Connector is created.
    /// </summary>
    [JsonPropertyName("VpcId")]
    public required string VpcId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of subnet identifiers in the VPC in which the AD Connector is created.
    /// </summary>
    [JsonPropertyName("SubnetIds")]
    public required IReadOnlyList<string> SubnetIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IP addresses of DNS servers or domain controllers in your self-managed directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerDnsIps")]
    public IReadOnlyList<string>? CustomerDnsIps { get; init; }

    /// <summary>
    /// The IPv6 addresses of DNS servers or domain controllers in your self-managed directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerDnsIpsV6")]
    public IReadOnlyList<string>? CustomerDnsIpsV6 { get; init; }

    /// <summary>
    /// The user name of an account in your self-managed directory that is used to connect to the directory. This account must have the following permissions: Read users and groups Create computer objects Join computers to the domain
    /// </summary>
    [JsonPropertyName("CustomerUserName")]
    public required string CustomerUserName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DirectoryConnectSettings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VpcId.ValueEquals(other.VpcId)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && CustomerDnsIps.ValueEquals(other.CustomerDnsIps)
            && CustomerDnsIpsV6.ValueEquals(other.CustomerDnsIpsV6)
            && CustomerUserName.ValueEquals(other.CustomerUserName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VpcId);
        hash.AddValue(SubnetIds);
        hash.AddValue(CustomerDnsIps);
        hash.AddValue(CustomerDnsIpsV6);
        hash.AddValue(CustomerUserName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
