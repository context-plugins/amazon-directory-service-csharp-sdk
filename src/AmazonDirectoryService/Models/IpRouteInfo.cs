using System;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record IpRouteInfo
{
    /// <summary>
    /// Identifier (ID) of the directory associated with the IP addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectoryId")]
    public string? DirectoryId { get; init; }

    /// <summary>
    /// IP address block in the IpRoute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrIp")]
    public string? CidrIp { get; init; }

    /// <summary>
    /// IPv6 address block in the IpRoute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrIpv6")]
    public string? CidrIpv6 { get; init; }

    /// <summary>
    /// The status of the IP address block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpRouteStatusMsg")]
    public IpRouteStatusMsg? IpRouteStatusMsg { get; init; }

    /// <summary>
    /// The date and time the address block was added to the directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddedDateTime")]
    public DateTimeOffset? AddedDateTime { get; init; }

    /// <summary>
    /// The reason for the IpRouteStatusMsg.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpRouteStatusReason")]
    public string? IpRouteStatusReason { get; init; }

    /// <summary>
    /// Description of the IpRouteInfo.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
