using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record DisableLdapsRequest
{
    /// <summary>
    /// The identifier of the directory.
    /// </summary>
    [JsonPropertyName("DirectoryId")]
    public required string DirectoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of LDAP security to enable. Currently only the value Client is supported.
    /// </summary>
    [JsonPropertyName("Type")]
    public string Type { get; } = "Client";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
