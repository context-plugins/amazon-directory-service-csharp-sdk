using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the VerifyTrust operation.
/// </summary>
public sealed record VerifyTrustOperationRequest
{
    public required XAmzTargetVerifyTrust XAmzTarget { get; init; }
}
