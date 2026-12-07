using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record DescribeAdAssessmentResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Assessment")]
    public Assessment? Assessment { get; init; }

    /// <summary>
    /// A list of assessment reports containing validation results for each domain controller and test category. Each report includes specific validation details and outcomes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssessmentReports")]
    public IReadOnlyList<AssessmentReport>? AssessmentReports { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAdAssessmentResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Assessment.ValueEquals(other.Assessment)
            && AssessmentReports.ValueEquals(other.AssessmentReports)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Assessment);
        hash.AddValue(AssessmentReports);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
