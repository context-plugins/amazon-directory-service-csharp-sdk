using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record RemoveIpRoutesRequest
{
    /// <summary>
    /// Identifier (ID) of the directory from which you want to remove the IP addresses.
    /// </summary>
    [JsonPropertyName("DirectoryId")]
    public required string DirectoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// IP address blocks that you want to remove.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrIps")]
    public IReadOnlyList<string>? CidrIps { get; init; }

    /// <summary>
    /// IPv6 address blocks that you want to remove.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrIpv6s")]
    public IReadOnlyList<string>? CidrIpv6S { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RemoveIpRoutesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DirectoryId.ValueEquals(other.DirectoryId)
            && CidrIps.ValueEquals(other.CidrIps)
            && CidrIpv6S.ValueEquals(other.CidrIpv6S)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DirectoryId);
        hash.AddValue(CidrIps);
        hash.AddValue(CidrIpv6S);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
