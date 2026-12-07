using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record CreateAliasRequest
{
    /// <summary>
    /// The identifier of the directory for which to create the alias.
    /// </summary>
    [JsonPropertyName("DirectoryId")]
    public required string DirectoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The requested alias. The alias must be unique amongst all aliases in Amazon Web Services. This operation throws an EntityAlreadyExistsException error if the alias already exists.
    /// </summary>
    [JsonPropertyName("Alias")]
    public required string Alias
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
