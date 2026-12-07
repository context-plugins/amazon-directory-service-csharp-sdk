using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record Member
{
    /// <summary>
    /// The unique security identifier (SID) of the group member.
    /// </summary>
    [JsonPropertyName("SID")]
    public required string Sid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the group member.
    /// </summary>
    [JsonPropertyName("SAMAccountName")]
    public required string SamAccountName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The AD type of the member object.
    /// </summary>
    [JsonPropertyName("MemberType")]
    public required MemberType MemberType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
