using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record RadiusSettings
{
    /// <summary>
    /// The fully qualified domain name (FQDN) or IP addresses of the RADIUS server endpoints, or the FQDN or IP addresses of your RADIUS server load balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RadiusServers")]
    public IReadOnlyList<string>? RadiusServers { get; init; }

    /// <summary>
    /// The IPv6 addresses of the RADIUS server endpoints or RADIUS server load balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RadiusServersIpv6")]
    public IReadOnlyList<string>? RadiusServersIpv6 { get; init; }

    /// <summary>
    /// The port that your RADIUS server is using for communications. Your self-managed network must allow inbound traffic over this port from the Directory Service servers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RadiusPort")]
    public int? RadiusPort { get; init; }

    /// <summary>
    /// The amount of time, in seconds, to wait for the RADIUS server to respond.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RadiusTimeout")]
    public int? RadiusTimeout { get; init; }

    /// <summary>
    /// The maximum number of times that communication with the RADIUS server is retried after the initial attempt.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RadiusRetries")]
    public int? RadiusRetries { get; init; }

    /// <summary>
    /// Required for enabling RADIUS on the directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SharedSecret")]
    public string? SharedSecret { get; init; }

    /// <summary>
    /// The protocol specified for your RADIUS endpoints.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthenticationProtocol")]
    public AuthenticationProtocol? AuthenticationProtocol { get; init; }

    /// <summary>
    /// Not currently used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayLabel")]
    public string? DisplayLabel { get; init; }

    /// <summary>
    /// Not currently used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseSameUsername")]
    public bool? UseSameUsername { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RadiusSettings? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RadiusServers.ValueEquals(other.RadiusServers)
            && RadiusServersIpv6.ValueEquals(other.RadiusServersIpv6)
            && RadiusPort.ValueEquals(other.RadiusPort)
            && RadiusTimeout.ValueEquals(other.RadiusTimeout)
            && RadiusRetries.ValueEquals(other.RadiusRetries)
            && SharedSecret.ValueEquals(other.SharedSecret)
            && AuthenticationProtocol.ValueEquals(other.AuthenticationProtocol)
            && DisplayLabel.ValueEquals(other.DisplayLabel)
            && UseSameUsername.ValueEquals(other.UseSameUsername)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RadiusServers);
        hash.AddValue(RadiusServersIpv6);
        hash.AddValue(RadiusPort);
        hash.AddValue(RadiusTimeout);
        hash.AddValue(RadiusRetries);
        hash.AddValue(SharedSecret);
        hash.AddValue(AuthenticationProtocol);
        hash.AddValue(DisplayLabel);
        hash.AddValue(UseSameUsername);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
