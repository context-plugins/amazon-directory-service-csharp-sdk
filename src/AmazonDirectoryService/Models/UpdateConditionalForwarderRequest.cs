using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record UpdateConditionalForwarderRequest
{
    /// <summary>
    /// The directory ID of the Amazon Web Services directory for which to update the conditional forwarder.
    /// </summary>
    [JsonPropertyName("DirectoryId")]
    public required string DirectoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The fully qualified domain name (FQDN) of the remote domain with which you will set up a trust relationship.
    /// </summary>
    [JsonPropertyName("RemoteDomainName")]
    public required string RemoteDomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The updated IP addresses of the remote DNS server associated with the conditional forwarder.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsIpAddrs")]
    public IReadOnlyList<string>? DnsIpAddrs { get; init; }

    /// <summary>
    /// The updated IPv6 addresses of the remote DNS server associated with the conditional forwarder.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsIpv6Addrs")]
    public IReadOnlyList<string>? DnsIpv6Addrs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateConditionalForwarderRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DirectoryId.ValueEquals(other.DirectoryId)
            && RemoteDomainName.ValueEquals(other.RemoteDomainName)
            && DnsIpAddrs.ValueEquals(other.DnsIpAddrs)
            && DnsIpv6Addrs.ValueEquals(other.DnsIpv6Addrs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DirectoryId);
        hash.AddValue(RemoteDomainName);
        hash.AddValue(DnsIpAddrs);
        hash.AddValue(DnsIpv6Addrs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
