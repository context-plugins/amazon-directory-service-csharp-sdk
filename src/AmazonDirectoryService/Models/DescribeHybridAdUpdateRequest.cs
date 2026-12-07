using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record DescribeHybridAdUpdateRequest
{
    /// <summary>
    /// The identifier of the hybrid directory for which to retrieve update information.
    /// </summary>
    [JsonPropertyName("DirectoryId")]
    public required string DirectoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of update activities to retrieve. Valid values include SelfManagedInstances and HybridAdministratorAccount.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateType")]
    public UpdateTypeAwsDirectoryServiceOperationsApi? UpdateType { get; init; }

    /// <summary>
    /// The pagination token from a previous request to DescribeHybridADUpdate. Pass null if this is the first request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
