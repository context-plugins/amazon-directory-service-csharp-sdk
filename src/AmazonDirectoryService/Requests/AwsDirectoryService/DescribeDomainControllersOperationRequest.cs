using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DescribeDomainControllers operation.
/// </summary>
public sealed record DescribeDomainControllersOperationRequest
{
    public required XAmzTargetDescribeDomainControllers XAmzTarget { get; init; }
}
