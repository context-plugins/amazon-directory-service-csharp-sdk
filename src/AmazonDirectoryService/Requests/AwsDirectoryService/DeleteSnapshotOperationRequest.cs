using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DeleteSnapshot operation.
/// </summary>
public sealed record DeleteSnapshotOperationRequest
{
    public required XAmzTargetDeleteSnapshot XAmzTarget { get; init; }
}
