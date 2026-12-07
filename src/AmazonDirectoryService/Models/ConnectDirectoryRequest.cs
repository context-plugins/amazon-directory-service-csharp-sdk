using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record ConnectDirectoryRequest
{
    /// <summary>
    /// The fully qualified name of your self-managed directory, such as corp.example.com.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The NetBIOS name of your self-managed directory, such as CORP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShortName")]
    public string? ShortName { get; init; }

    /// <summary>
    /// The password for your self-managed user account.
    /// </summary>
    [JsonPropertyName("Password")]
    public required string Password
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description for the directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The size of the directory.
    /// </summary>
    [JsonPropertyName("Size")]
    public required Size Size
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("ConnectSettings")]
    public required DirectoryConnectSettings ConnectSettings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tags to be assigned to AD Connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The network type for your directory. The default value is IPv4 or IPv6 based on the provided subnet capabilities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public NetworkType? NetworkType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectDirectoryRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && ShortName.ValueEquals(other.ShortName)
            && Password.ValueEquals(other.Password)
            && Description.ValueEquals(other.Description)
            && Size.ValueEquals(other.Size)
            && ConnectSettings.ValueEquals(other.ConnectSettings)
            && Tags.ValueEquals(other.Tags)
            && NetworkType.ValueEquals(other.NetworkType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(ShortName);
        hash.AddValue(Password);
        hash.AddValue(Description);
        hash.AddValue(Size);
        hash.AddValue(ConnectSettings);
        hash.AddValue(Tags);
        hash.AddValue(NetworkType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
