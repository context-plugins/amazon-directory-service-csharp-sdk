using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the UpdateTrust operation.
/// </summary>
public sealed record UpdateTrustOperationRequest
{
    public required XAmzTargetUpdateTrust XAmzTarget { get; init; }
}
