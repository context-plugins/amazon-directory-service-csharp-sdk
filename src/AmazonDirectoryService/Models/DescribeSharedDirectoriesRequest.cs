using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record DescribeSharedDirectoriesRequest
{
    /// <summary>
    /// Returns the identifier of the directory in the directory owner account.
    /// </summary>
    [JsonPropertyName("OwnerDirectoryId")]
    public required string OwnerDirectoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of identifiers of all shared directories in your account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SharedDirectoryIds")]
    public IReadOnlyList<string>? SharedDirectoryIds { get; init; }

    /// <summary>
    /// The DescribeSharedDirectoriesResult.NextToken value from a previous call to DescribeSharedDirectories. Pass null if this is the first call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The number of shared directories to return in the response object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Limit")]
    public int? Limit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeSharedDirectoriesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OwnerDirectoryId.ValueEquals(other.OwnerDirectoryId)
            && SharedDirectoryIds.ValueEquals(other.SharedDirectoryIds)
            && NextToken.ValueEquals(other.NextToken)
            && Limit.ValueEquals(other.Limit)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OwnerDirectoryId);
        hash.AddValue(SharedDirectoryIds);
        hash.AddValue(NextToken);
        hash.AddValue(Limit);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
