using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the UnshareDirectory operation.
/// </summary>
public sealed record UnshareDirectoryOperationRequest
{
    public required XAmzTargetUnshareDirectory XAmzTarget { get; init; }
}
