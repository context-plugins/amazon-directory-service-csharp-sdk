using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record HybridCustomerInstancesSettings
{
    /// <summary>
    /// The IP addresses of the DNS servers or domain controllers in your self-managed AD environment.
    /// </summary>
    [JsonPropertyName("CustomerDnsIps")]
    public required IReadOnlyList<string> CustomerDnsIps
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifiers of the self-managed instances with SSM used in hybrid directory.
    /// </summary>
    [JsonPropertyName("InstanceIds")]
    public required IReadOnlyList<string> InstanceIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HybridCustomerInstancesSettings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CustomerDnsIps.ValueEquals(other.CustomerDnsIps)
            && InstanceIds.ValueEquals(other.InstanceIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CustomerDnsIps);
        hash.AddValue(InstanceIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
