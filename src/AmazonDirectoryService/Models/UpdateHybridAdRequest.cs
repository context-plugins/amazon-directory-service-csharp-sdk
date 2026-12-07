using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record UpdateHybridAdRequest
{
    /// <summary>
    /// The identifier of the hybrid directory to update.
    /// </summary>
    [JsonPropertyName("DirectoryId")]
    public required string DirectoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HybridAdministratorAccountUpdate")]
    public HybridAdministratorAccountUpdate? HybridAdministratorAccountUpdate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelfManagedInstancesSettings")]
    public HybridCustomerInstancesSettings? SelfManagedInstancesSettings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
