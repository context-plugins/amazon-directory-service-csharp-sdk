using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the UpdateNumberOfDomainControllers operation.
/// </summary>
public sealed record UpdateNumberOfDomainControllersOperationRequest
{
    public required XAmzTargetUpdateNumberOfDomainControllers XAmzTarget { get; init; }
}
