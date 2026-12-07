using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record Assessment
{
    /// <summary>
    /// The unique identifier of the directory assessment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssessmentId")]
    public string? AssessmentId { get; init; }

    /// <summary>
    /// The identifier of the directory associated with this assessment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectoryId")]
    public string? DirectoryId { get; init; }

    /// <summary>
    /// The fully qualified domain name (FQDN) of the Active Directory domain being assessed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsName")]
    public string? DnsName { get; init; }

    /// <summary>
    /// The date and time when the assessment was initiated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The date and time when the assessment status was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdateDateTime")]
    public DateTimeOffset? LastUpdateDateTime { get; init; }

    /// <summary>
    /// The current status of the assessment. Valid values include SUCCESS, FAILED, PENDING, and IN_PROGRESS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// A detailed status code providing additional information about the assessment state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusCode")]
    public string? StatusCode { get; init; }

    /// <summary>
    /// A human-readable description of the current assessment status, including any error details or progress information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The IP addresses of the DNS servers or domain controllers in your self-managed AD environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerDnsIps")]
    public IReadOnlyList<string>? CustomerDnsIps { get; init; }

    /// <summary>
    /// Contains Amazon VPC information for the StartADAssessment operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// A list of subnet identifiers in the Amazon VPC in which the hybrid directory is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    /// <summary>
    /// The security groups identifiers attached to the network interfaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    /// <summary>
    /// The identifiers of the self-managed AD instances used to perform the assessment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SelfManagedInstanceIds")]
    public IReadOnlyList<string>? SelfManagedInstanceIds { get; init; }

    /// <summary>
    /// The type of assessment report generated. Valid values are CUSTOMER and SYSTEM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReportType")]
    public string? ReportType { get; init; }

    /// <summary>
    /// The version of the assessment framework used to evaluate your self-managed AD environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Version")]
    public string? Version { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Assessment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssessmentId.ValueEquals(other.AssessmentId)
            && DirectoryId.ValueEquals(other.DirectoryId)
            && DnsName.ValueEquals(other.DnsName)
            && StartTime.ValueEquals(other.StartTime)
            && LastUpdateDateTime.ValueEquals(other.LastUpdateDateTime)
            && Status.ValueEquals(other.Status)
            && StatusCode.ValueEquals(other.StatusCode)
            && StatusReason.ValueEquals(other.StatusReason)
            && CustomerDnsIps.ValueEquals(other.CustomerDnsIps)
            && VpcId.ValueEquals(other.VpcId)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && SelfManagedInstanceIds.ValueEquals(other.SelfManagedInstanceIds)
            && ReportType.ValueEquals(other.ReportType)
            && Version.ValueEquals(other.Version)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssessmentId);
        hash.AddValue(DirectoryId);
        hash.AddValue(DnsName);
        hash.AddValue(StartTime);
        hash.AddValue(LastUpdateDateTime);
        hash.AddValue(Status);
        hash.AddValue(StatusCode);
        hash.AddValue(StatusReason);
        hash.AddValue(CustomerDnsIps);
        hash.AddValue(VpcId);
        hash.AddValue(SubnetIds);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(SelfManagedInstanceIds);
        hash.AddValue(ReportType);
        hash.AddValue(Version);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
