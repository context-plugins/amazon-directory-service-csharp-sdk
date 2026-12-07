using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record UnshareTarget
{
    /// <summary>
    /// Identifier of the directory consumer account.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Type of identifier to be used in the Id field.
    /// </summary>
    [JsonPropertyName("Type")]
    public string Type { get; } = "ACCOUNT";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
