using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record SharedDirectory
{
    /// <summary>
    /// Identifier of the directory owner account, which contains the directory that has been shared to the consumer account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerAccountId")]
    public string? OwnerAccountId { get; init; }

    /// <summary>
    /// Identifier of the directory in the directory owner account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerDirectoryId")]
    public string? OwnerDirectoryId { get; init; }

    /// <summary>
    /// The method used when sharing a directory to determine whether the directory should be shared within your Amazon Web Services organization (ORGANIZATIONS) or with any Amazon Web Services account by sending a shared directory request (HANDSHAKE).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShareMethod")]
    public ShareMethod? ShareMethod { get; init; }

    /// <summary>
    /// Identifier of the directory consumer account that has access to the shared directory (OwnerDirectoryId) in the directory owner account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SharedAccountId")]
    public string? SharedAccountId { get; init; }

    /// <summary>
    /// Identifier of the shared directory in the directory consumer account. This identifier is different for each directory owner account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SharedDirectoryId")]
    public string? SharedDirectoryId { get; init; }

    /// <summary>
    /// Current directory status of the shared Managed Microsoft AD directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShareStatus")]
    public ShareStatus? ShareStatus { get; init; }

    /// <summary>
    /// A directory share request that is sent by the directory owner to the directory consumer. The request includes a typed message to help the directory consumer administrator determine whether to approve or reject the share invitation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShareNotes")]
    public string? ShareNotes { get; init; }

    /// <summary>
    /// The date and time that the shared directory was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedDateTime")]
    public DateTimeOffset? CreatedDateTime { get; init; }

    /// <summary>
    /// The date and time that the shared directory was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedDateTime")]
    public DateTimeOffset? LastUpdatedDateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
