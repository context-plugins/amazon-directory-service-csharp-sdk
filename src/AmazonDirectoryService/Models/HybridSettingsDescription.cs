using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record HybridSettingsDescription
{
    /// <summary>
    /// The IP addresses of the DNS servers in your self-managed AD environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelfManagedDnsIpAddrs")]
    public IReadOnlyList<string>? SelfManagedDnsIpAddrs { get; init; }

    /// <summary>
    /// The identifiers of the self-managed instances with SSM used for hybrid directory operations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelfManagedInstanceIds")]
    public IReadOnlyList<string>? SelfManagedInstanceIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HybridSettingsDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SelfManagedDnsIpAddrs.ValueEquals(other.SelfManagedDnsIpAddrs)
            && SelfManagedInstanceIds.ValueEquals(other.SelfManagedInstanceIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SelfManagedDnsIpAddrs);
        hash.AddValue(SelfManagedInstanceIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
