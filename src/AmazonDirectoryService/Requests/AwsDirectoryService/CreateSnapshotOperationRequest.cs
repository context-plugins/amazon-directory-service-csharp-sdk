using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the CreateSnapshot operation.
/// </summary>
public sealed record CreateSnapshotOperationRequest
{
    public required XAmzTargetCreateSnapshot XAmzTarget { get; init; }
}
