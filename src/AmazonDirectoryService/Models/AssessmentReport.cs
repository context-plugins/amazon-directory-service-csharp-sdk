using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Extensions;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record AssessmentReport
{
    /// <summary>
    /// The IP address of the domain controller that was tested during the assessment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainControllerIp")]
    public string? DomainControllerIp { get; init; }

    /// <summary>
    /// A list of validation results for different test categories performed against this domain controller.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Validations")]
    public IReadOnlyList<AssessmentValidation>? Validations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssessmentReport? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainControllerIp.ValueEquals(other.DomainControllerIp)
            && Validations.ValueEquals(other.Validations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainControllerIp);
        hash.AddValue(Validations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
