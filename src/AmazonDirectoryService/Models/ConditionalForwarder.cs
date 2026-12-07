using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record ConditionalForwarder
{
    /// <summary>
    /// The fully qualified domain name (FQDN) of the remote domains pointed to by the conditional forwarder.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoteDomainName")]
    public string? RemoteDomainName { get; init; }

    /// <summary>
    /// The IP addresses of the remote DNS server associated with RemoteDomainName. This is the IP address of the DNS server that your conditional forwarder points to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsIpAddrs")]
    public IReadOnlyList<string>? DnsIpAddrs { get; init; }

    /// <summary>
    /// The IPv6 addresses of the remote DNS server associated with RemoteDomainName. This is the IPv6 address of the DNS server that your conditional forwarder points to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsIpv6Addrs")]
    public IReadOnlyList<string>? DnsIpv6Addrs { get; init; }

    /// <summary>
    /// The replication scope of the conditional forwarder. The only allowed value is Domain, which will replicate the conditional forwarder to all of the domain controllers for your Amazon Web Services directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationScope")]
    public ReplicationScope? ReplicationScope { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConditionalForwarder? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RemoteDomainName.ValueEquals(other.RemoteDomainName)
            && DnsIpAddrs.ValueEquals(other.DnsIpAddrs)
            && DnsIpv6Addrs.ValueEquals(other.DnsIpv6Addrs)
            && ReplicationScope.ValueEquals(other.ReplicationScope)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RemoteDomainName);
        hash.AddValue(DnsIpAddrs);
        hash.AddValue(DnsIpv6Addrs);
        hash.AddValue(ReplicationScope);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
