using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the AddRegion operation.
/// </summary>
public sealed record AddRegionOperationRequest
{
    public required XAmzTargetAddRegion XAmzTarget { get; init; }
}
