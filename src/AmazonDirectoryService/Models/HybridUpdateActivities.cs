using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record HybridUpdateActivities
{
    /// <summary>
    /// A list of update activities related to the self-managed instances with SSM in the self-managed instances with SSM hybrid directory configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelfManagedInstances")]
    public IReadOnlyList<HybridUpdateInfoEntry>? SelfManagedInstances { get; init; }

    /// <summary>
    /// A list of update activities related to hybrid directory administrator account changes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HybridAdministratorAccount")]
    public IReadOnlyList<HybridUpdateInfoEntry>? HybridAdministratorAccount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HybridUpdateActivities? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SelfManagedInstances.ValueEquals(other.SelfManagedInstances)
            && HybridAdministratorAccount.ValueEquals(other.HybridAdministratorAccount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SelfManagedInstances);
        hash.AddValue(HybridAdministratorAccount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
