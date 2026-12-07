using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the RemoveRegion operation.
/// </summary>
public sealed record RemoveRegionOperationRequest
{
    public required XAmzTargetRemoveRegion XAmzTarget { get; init; }
}
