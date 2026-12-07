using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record AssessmentConfiguration
{
    /// <summary>
    /// A list of IP addresses for the DNS servers or domain controllers in your self-managed AD that are tested during the assessment.
    /// </summary>
    [JsonPropertyName("CustomerDnsIps")]
    public required IReadOnlyList<string> CustomerDnsIps
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The fully qualified domain name (FQDN) of the self-managed AD domain to assess.
    /// </summary>
    [JsonPropertyName("DnsName")]
    public required string DnsName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("VpcSettings")]
    public required DirectoryVpcSettings VpcSettings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifiers of the self-managed instances with SSM that are used to perform connectivity and validation tests.
    /// </summary>
    [JsonPropertyName("InstanceIds")]
    public required IReadOnlyList<string> InstanceIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// By default, the service attaches a security group to allow network access to the self-managed nodes in your Amazon VPC. You can optionally supply your own security group that allows network traffic to and from your self-managed domain controllers outside of your Amazon VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssessmentConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CustomerDnsIps.ValueEquals(other.CustomerDnsIps)
            && DnsName.ValueEquals(other.DnsName)
            && VpcSettings.ValueEquals(other.VpcSettings)
            && InstanceIds.ValueEquals(other.InstanceIds)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CustomerDnsIps);
        hash.AddValue(DnsName);
        hash.AddValue(VpcSettings);
        hash.AddValue(InstanceIds);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
