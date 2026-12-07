using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record OwnerDirectoryDescription
{
    /// <summary>
    /// Identifier of the Managed Microsoft AD directory in the directory owner account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectoryId")]
    public string? DirectoryId { get; init; }

    /// <summary>
    /// Identifier of the directory owner account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// IP address of the directory’s domain controllers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsIpAddrs")]
    public IReadOnlyList<string>? DnsIpAddrs { get; init; }

    /// <summary>
    /// IPv6 addresses of the directory’s domain controllers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsIpv6Addrs")]
    public IReadOnlyList<string>? DnsIpv6Addrs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcSettings")]
    public DirectoryVpcSettingsDescription? VpcSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RadiusSettings")]
    public RadiusSettings? RadiusSettings { get; init; }

    /// <summary>
    /// The status of the RADIUS server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RadiusStatus")]
    public RadiusStatusOwnerDirectoryDescription? RadiusStatus { get; init; }

    /// <summary>
    /// Network type of the directory in the directory owner account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public NetworkTypeOwnerDirectoryDescription? NetworkType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OwnerDirectoryDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DirectoryId.ValueEquals(other.DirectoryId)
            && AccountId.ValueEquals(other.AccountId)
            && DnsIpAddrs.ValueEquals(other.DnsIpAddrs)
            && DnsIpv6Addrs.ValueEquals(other.DnsIpv6Addrs)
            && VpcSettings.ValueEquals(other.VpcSettings)
            && RadiusSettings.ValueEquals(other.RadiusSettings)
            && RadiusStatus.ValueEquals(other.RadiusStatus)
            && NetworkType.ValueEquals(other.NetworkType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DirectoryId);
        hash.AddValue(AccountId);
        hash.AddValue(DnsIpAddrs);
        hash.AddValue(DnsIpv6Addrs);
        hash.AddValue(VpcSettings);
        hash.AddValue(RadiusSettings);
        hash.AddValue(RadiusStatus);
        hash.AddValue(NetworkType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
