using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DeleteTrust operation.
/// </summary>
public sealed record DeleteTrustOperationRequest
{
    public required XAmzTargetDeleteTrust XAmzTarget { get; init; }
}
