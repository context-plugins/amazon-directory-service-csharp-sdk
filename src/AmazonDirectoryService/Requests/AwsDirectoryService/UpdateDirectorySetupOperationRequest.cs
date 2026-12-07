using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the UpdateDirectorySetup operation.
/// </summary>
public sealed record UpdateDirectorySetupOperationRequest
{
    public required XAmzTargetUpdateDirectorySetup XAmzTarget { get; init; }
}
