using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AdAssessment;

/// <summary>
/// The inputs of the DescribeAdAssessment operation.
/// </summary>
public sealed record DescribeAdAssessmentOperationRequest
{
    public required XAmzTargetDescribeAdAssessment XAmzTarget { get; init; }
}
