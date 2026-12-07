using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.CaEnrollmentPolicy;

/// <summary>
/// The inputs of the DescribeCaEnrollmentPolicy operation.
/// </summary>
public sealed record DescribeCaEnrollmentPolicyOperationRequest
{
    public required XAmzTargetAwsDirectoryServiceCaEnrollmentPolicyApi XAmzTarget { get; init; }
}
