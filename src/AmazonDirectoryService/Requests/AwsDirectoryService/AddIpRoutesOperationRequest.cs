using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the AddIpRoutes operation.
/// </summary>
public sealed record AddIpRoutesOperationRequest
{
    public required XAmzTargetAddIpRoutes XAmzTarget { get; init; }
}
