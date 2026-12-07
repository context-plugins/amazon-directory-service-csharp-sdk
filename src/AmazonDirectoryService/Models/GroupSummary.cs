using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record GroupSummary
{
    /// <summary>
    /// The unique security identifier (SID) of the group.
    /// </summary>
    [JsonPropertyName("SID")]
    public required string Sid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the group.
    /// </summary>
    [JsonPropertyName("SAMAccountName")]
    public required string SamAccountName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The AD group type. For details, see Active Directory security group type.
    /// </summary>
    [JsonPropertyName("GroupType")]
    public required GroupType GroupType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The scope of the AD group. For details, see Active Directory security groups.
    /// </summary>
    [JsonPropertyName("GroupScope")]
    public required GroupScope GroupScope
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
