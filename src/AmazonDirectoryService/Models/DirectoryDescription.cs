using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Models;

public record DirectoryDescription
{
    /// <summary>
    /// The directory identifier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectoryId")]
    public string? DirectoryId { get; init; }

    /// <summary>
    /// The fully qualified name of the directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The short name of the directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShortName")]
    public string? ShortName { get; init; }

    /// <summary>
    /// The directory size.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Size")]
    public SizeDirectoryDescription? Size { get; init; }

    /// <summary>
    /// The edition associated with this directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Edition")]
    public EditionDirectoryDescription? Edition { get; init; }

    /// <summary>
    /// The alias for the directory. If no alias exists, the alias is the directory identifier, such as d-XXXXXXXXXX.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Alias")]
    public string? Alias { get; init; }

    /// <summary>
    /// The access URL for the directory, such as http://.awsapps.com. If no alias exists, is the directory identifier, such as d-XXXXXXXXXX.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessUrl")]
    public string? AccessUrl { get; init; }

    /// <summary>
    /// The description for the directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The IP addresses of the DNS servers for the directory. For a Simple AD or Microsoft AD directory, these are the IP addresses of the Simple AD or Microsoft AD directory servers. For an AD Connector directory, these are the IP addresses of self-managed directory to which the AD Connector is connected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsIpAddrs")]
    public IReadOnlyList<string>? DnsIpAddrs { get; init; }

    /// <summary>
    /// The IPv6 addresses of the DNS servers for the directory. For a Simple AD or Microsoft AD directory, these are the IPv6 addresses of the Simple AD or Microsoft AD directory servers. For an AD Connector directory, these are the IPv6 addresses of the DNS servers or domain controllers in your self-managed directory to which the AD Connector is connected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsIpv6Addrs")]
    public IReadOnlyList<string>? DnsIpv6Addrs { get; init; }

    /// <summary>
    /// The current stage of the directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Stage")]
    public Stage? Stage { get; init; }

    /// <summary>
    /// Current directory status of the shared Managed Microsoft AD directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShareStatus")]
    public ShareStatus? ShareStatus { get; init; }

    /// <summary>
    /// The method used when sharing a directory to determine whether the directory should be shared within your Amazon Web Services organization (ORGANIZATIONS) or with any Amazon Web Services account by sending a shared directory request (HANDSHAKE).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShareMethod")]
    public ShareMethod? ShareMethod { get; init; }

    /// <summary>
    /// A directory share request that is sent by the directory owner to the directory consumer. The request includes a typed message to help the directory consumer administrator determine whether to approve or reject the share invitation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShareNotes")]
    public string? ShareNotes { get; init; }

    /// <summary>
    /// The date and time when the directory was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchTime")]
    public DateTimeOffset? LaunchTime { get; init; }

    /// <summary>
    /// The date and time when the stage was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StageLastUpdatedDateTime")]
    public DateTimeOffset? StageLastUpdatedDateTime { get; init; }

    /// <summary>
    /// The directory type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeDirectoryDescription? Type { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcSettings")]
    public DirectoryVpcSettingsDescription? VpcSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectSettings")]
    public DirectoryConnectSettingsDescription? ConnectSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RadiusSettings")]
    public RadiusSettings? RadiusSettings { get; init; }

    /// <summary>
    /// The status of the RADIUS MFA server connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RadiusStatus")]
    public RadiusStatus? RadiusStatus { get; init; }

    /// <summary>
    /// Additional information about the directory stage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StageReason")]
    public string? StageReason { get; init; }

    /// <summary>
    /// Indicates whether single sign-on is enabled for the directory. For more information, see EnableSso and DisableSso.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SsoEnabled")]
    public bool? SsoEnabled { get; init; }

    /// <summary>
    /// The desired number of domain controllers in the directory if the directory is Microsoft AD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DesiredNumberOfDomainControllers")]
    public int? DesiredNumberOfDomainControllers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerDirectoryDescription")]
    public OwnerDirectoryDescription? OwnerDirectoryDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegionsInfo")]
    public RegionsInfo? RegionsInfo { get; init; }

    /// <summary>
    /// The operating system (OS) version of the directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OsVersion")]
    public OsVersion? OsVersion { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HybridSettings")]
    public HybridSettingsDescription? HybridSettings { get; init; }

    /// <summary>
    /// The network type of the directory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkType")]
    public NetworkTypeDirectoryDescription? NetworkType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DirectoryDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DirectoryId.ValueEquals(other.DirectoryId)
            && Name.ValueEquals(other.Name)
            && ShortName.ValueEquals(other.ShortName)
            && Size.ValueEquals(other.Size)
            && Edition.ValueEquals(other.Edition)
            && Alias.ValueEquals(other.Alias)
            && AccessUrl.ValueEquals(other.AccessUrl)
            && Description.ValueEquals(other.Description)
            && DnsIpAddrs.ValueEquals(other.DnsIpAddrs)
            && DnsIpv6Addrs.ValueEquals(other.DnsIpv6Addrs)
            && Stage.ValueEquals(other.Stage)
            && ShareStatus.ValueEquals(other.ShareStatus)
            && ShareMethod.ValueEquals(other.ShareMethod)
            && ShareNotes.ValueEquals(other.ShareNotes)
            && LaunchTime.ValueEquals(other.LaunchTime)
            && StageLastUpdatedDateTime.ValueEquals(other.StageLastUpdatedDateTime)
            && Type.ValueEquals(other.Type)
            && VpcSettings.ValueEquals(other.VpcSettings)
            && ConnectSettings.ValueEquals(other.ConnectSettings)
            && RadiusSettings.ValueEquals(other.RadiusSettings)
            && RadiusStatus.ValueEquals(other.RadiusStatus)
            && StageReason.ValueEquals(other.StageReason)
            && SsoEnabled.ValueEquals(other.SsoEnabled)
            && DesiredNumberOfDomainControllers.ValueEquals(other.DesiredNumberOfDomainControllers)
            && OwnerDirectoryDescription.ValueEquals(other.OwnerDirectoryDescription)
            && RegionsInfo.ValueEquals(other.RegionsInfo)
            && OsVersion.ValueEquals(other.OsVersion)
            && HybridSettings.ValueEquals(other.HybridSettings)
            && NetworkType.ValueEquals(other.NetworkType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DirectoryId);
        hash.AddValue(Name);
        hash.AddValue(ShortName);
        hash.AddValue(Size);
        hash.AddValue(Edition);
        hash.AddValue(Alias);
        hash.AddValue(AccessUrl);
        hash.AddValue(Description);
        hash.AddValue(DnsIpAddrs);
        hash.AddValue(DnsIpv6Addrs);
        hash.AddValue(Stage);
        hash.AddValue(ShareStatus);
        hash.AddValue(ShareMethod);
        hash.AddValue(ShareNotes);
        hash.AddValue(LaunchTime);
        hash.AddValue(StageLastUpdatedDateTime);
        hash.AddValue(Type);
        hash.AddValue(VpcSettings);
        hash.AddValue(ConnectSettings);
        hash.AddValue(RadiusSettings);
        hash.AddValue(RadiusStatus);
        hash.AddValue(StageReason);
        hash.AddValue(SsoEnabled);
        hash.AddValue(DesiredNumberOfDomainControllers);
        hash.AddValue(OwnerDirectoryDescription);
        hash.AddValue(RegionsInfo);
        hash.AddValue(OsVersion);
        hash.AddValue(HybridSettings);
        hash.AddValue(NetworkType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
