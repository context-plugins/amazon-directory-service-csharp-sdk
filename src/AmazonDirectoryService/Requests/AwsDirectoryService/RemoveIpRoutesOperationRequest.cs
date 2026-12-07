using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the RemoveIpRoutes operation.
/// </summary>
public sealed record RemoveIpRoutesOperationRequest
{
    public required XAmzTargetRemoveIpRoutes XAmzTarget { get; init; }
}
