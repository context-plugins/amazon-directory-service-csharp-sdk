using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.CaEnrollmentPolicy;

/// <summary>
/// The inputs of the EnableCaEnrollmentPolicy operation.
/// </summary>
public sealed record EnableCaEnrollmentPolicyOperationRequest
{
    public required XAmzTargetEnableCaEnrollmentPolicy XAmzTarget { get; init; }
}
