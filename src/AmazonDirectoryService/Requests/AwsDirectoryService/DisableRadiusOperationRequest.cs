using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DisableRadius operation.
/// </summary>
public sealed record DisableRadiusOperationRequest
{
    public required XAmzTargetDisableRadius XAmzTarget { get; init; }
}
