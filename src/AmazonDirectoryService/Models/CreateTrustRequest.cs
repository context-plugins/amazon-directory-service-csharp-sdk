using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record CreateTrustRequest
{
    /// <summary>
    /// The Directory ID of the Managed Microsoft AD directory for which to establish the trust relationship.
    /// </summary>
    [JsonPropertyName("DirectoryId")]
    public required string DirectoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Fully Qualified Domain Name (FQDN) of the external domain for which to create the trust relationship.
    /// </summary>
    [JsonPropertyName("RemoteDomainName")]
    public required string RemoteDomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The trust password. The trust password must be the same password that was used when creating the trust relationship on the external domain.
    /// </summary>
    [JsonPropertyName("TrustPassword")]
    public required string TrustPassword
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The direction of the trust relationship.
    /// </summary>
    [JsonPropertyName("TrustDirection")]
    public required TrustDirection TrustDirection
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The trust relationship type. Forest is the default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrustType")]
    public TrustType? TrustType { get; init; }

    /// <summary>
    /// The IP addresses of the remote DNS server associated with RemoteDomainName.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConditionalForwarderIpAddrs")]
    public IReadOnlyList<string>? ConditionalForwarderIpAddrs { get; init; }

    /// <summary>
    /// The IPv6 addresses of the remote DNS server associated with RemoteDomainName.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConditionalForwarderIpv6Addrs")]
    public IReadOnlyList<string>? ConditionalForwarderIpv6Addrs { get; init; }

    /// <summary>
    /// Optional parameter to enable selective authentication for the trust.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelectiveAuth")]
    public SelectiveAuth? SelectiveAuth { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateTrustRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DirectoryId.ValueEquals(other.DirectoryId)
            && RemoteDomainName.ValueEquals(other.RemoteDomainName)
            && TrustPassword.ValueEquals(other.TrustPassword)
            && TrustDirection.ValueEquals(other.TrustDirection)
            && TrustType.ValueEquals(other.TrustType)
            && ConditionalForwarderIpAddrs.ValueEquals(other.ConditionalForwarderIpAddrs)
            && ConditionalForwarderIpv6Addrs.ValueEquals(other.ConditionalForwarderIpv6Addrs)
            && SelectiveAuth.ValueEquals(other.SelectiveAuth)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DirectoryId);
        hash.AddValue(RemoteDomainName);
        hash.AddValue(TrustPassword);
        hash.AddValue(TrustDirection);
        hash.AddValue(TrustType);
        hash.AddValue(ConditionalForwarderIpAddrs);
        hash.AddValue(ConditionalForwarderIpv6Addrs);
        hash.AddValue(SelectiveAuth);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
