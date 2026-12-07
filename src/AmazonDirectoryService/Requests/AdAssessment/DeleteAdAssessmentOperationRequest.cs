using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AdAssessment;

/// <summary>
/// The inputs of the DeleteAdAssessment operation.
/// </summary>
public sealed record DeleteAdAssessmentOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
