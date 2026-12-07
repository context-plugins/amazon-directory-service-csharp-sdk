using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the EnableRadius operation.
/// </summary>
public sealed record EnableRadiusOperationRequest
{
    public required XAmzTargetEnableRadius XAmzTarget { get; init; }
}
