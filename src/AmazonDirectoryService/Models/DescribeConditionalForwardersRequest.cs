using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record DescribeConditionalForwardersRequest
{
    /// <summary>
    /// The directory ID for which to get the list of associated conditional forwarders.
    /// </summary>
    [JsonPropertyName("DirectoryId")]
    public required string DirectoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The fully qualified domain names (FQDN) of the remote domains for which to get the list of associated conditional forwarders. If this member is null, all conditional forwarders are returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemoteDomainNames")]
    public IReadOnlyList<string>? RemoteDomainNames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeConditionalForwardersRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DirectoryId.ValueEquals(other.DirectoryId)
            && RemoteDomainNames.ValueEquals(other.RemoteDomainNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DirectoryId);
        hash.AddValue(RemoteDomainNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
