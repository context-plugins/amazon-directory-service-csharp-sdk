using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record AssessmentSummary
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
    /// The IP addresses of the DNS servers or domain controllers in your self-managed AD environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerDnsIps")]
    public IReadOnlyList<string>? CustomerDnsIps { get; init; }

    /// <summary>
    /// The type of assessment report generated. Valid values include CUSTOMER and SYSTEM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReportType")]
    public string? ReportType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssessmentSummary? other)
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
            && CustomerDnsIps.ValueEquals(other.CustomerDnsIps)
            && ReportType.ValueEquals(other.ReportType)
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
        hash.AddValue(CustomerDnsIps);
        hash.AddValue(ReportType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
