using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the UpdateRadius operation.
/// </summary>
public sealed record UpdateRadiusOperationRequest
{
    public required XAmzTargetUpdateRadius XAmzTarget { get; init; }
}
