using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.CaEnrollmentPolicy;

/// <summary>
/// The inputs of the DisableCaEnrollmentPolicy operation.
/// </summary>
public sealed record DisableCaEnrollmentPolicyOperationRequest
{
    public required XAmzTargetDisableCaEnrollmentPolicy XAmzTarget { get; init; }
}
