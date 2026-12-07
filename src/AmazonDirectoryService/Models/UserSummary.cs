using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record UserSummary
{
    /// <summary>
    /// The unique security identifier (SID) of the user.
    /// </summary>
    [JsonPropertyName("SID")]
    public required string Sid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the user.
    /// </summary>
    [JsonPropertyName("SAMAccountName")]
    public required string SamAccountName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The first name of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GivenName")]
    public string? GivenName { get; init; }

    /// <summary>
    /// The last name of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Surname")]
    public string? Surname { get; init; }

    /// <summary>
    /// Indicates whether the user account is active.
    /// </summary>
    [JsonPropertyName("Enabled")]
    public required bool Enabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
