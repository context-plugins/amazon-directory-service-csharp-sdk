using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record NetworkUpdateSettings
{
    /// <summary>
    /// The target network type for the directory update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public NetworkTypeNetworkUpdateSettings? NetworkType { get; init; }

    /// <summary>
    /// IPv6 addresses of DNS servers or domain controllers in the self-managed directory. Required only when updating an AD Connector directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerDnsIpsV6")]
    public IReadOnlyList<string>? CustomerDnsIpsV6 { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkUpdateSettings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NetworkType.ValueEquals(other.NetworkType)
            && CustomerDnsIpsV6.ValueEquals(other.CustomerDnsIpsV6)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NetworkType);
        hash.AddValue(CustomerDnsIpsV6);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
