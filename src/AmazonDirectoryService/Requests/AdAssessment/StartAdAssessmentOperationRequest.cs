using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AdAssessment;

/// <summary>
/// The inputs of the StartAdAssessment operation.
/// </summary>
public sealed record StartAdAssessmentOperationRequest
{
    public required XAmzTargetStartAdAssessment XAmzTarget { get; init; }
}
