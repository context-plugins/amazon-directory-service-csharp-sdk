using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record StartSchemaExtensionRequest
{
    /// <summary>
    /// The identifier of the directory for which the schema extension will be applied to.
    /// </summary>
    [JsonPropertyName("DirectoryId")]
    public required string DirectoryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If true, creates a snapshot of the directory before applying the schema extension.
    /// </summary>
    [JsonPropertyName("CreateSnapshotBeforeSchemaExtension")]
    public required bool CreateSnapshotBeforeSchemaExtension { get; init; }

    /// <summary>
    /// The LDIF file represented as a string. To construct the LdifContent string, precede each line as it would be formatted in an ldif file with \n. See the example request below for more details. The file size can be no larger than 1MB.
    /// </summary>
    [JsonPropertyName("LdifContent")]
    public required string LdifContent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the schema extension.
    /// </summary>
    [JsonPropertyName("Description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
