using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record UpdateNumberOfDomainControllersRequest
{
    /// <summary>
    /// Identifier of the directory to which the domain controllers will be added or removed.
    /// </summary>
    [JsonPropertyName("DirectoryId")]
    public required string DirectoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of domain controllers desired in the directory.
    /// </summary>
    [JsonPropertyName("DesiredNumber")]
    public required int DesiredNumber { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
