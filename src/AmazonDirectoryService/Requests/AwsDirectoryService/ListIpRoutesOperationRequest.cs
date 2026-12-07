using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the ListIpRoutes operation.
/// </summary>
public sealed record ListIpRoutesOperationRequest
{
    public required XAmzTargetListIpRoutes XAmzTarget { get; init; }
}
