using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AdAssessment;

/// <summary>
/// The inputs of the ListAdAssessments operation.
/// </summary>
public sealed record ListAdAssessmentsOperationRequest
{
    public required XAmzTargetListAdAssessments XAmzTarget { get; init; }
}
