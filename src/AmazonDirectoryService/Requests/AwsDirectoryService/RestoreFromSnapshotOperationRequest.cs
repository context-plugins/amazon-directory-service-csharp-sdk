using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the RestoreFromSnapshot operation.
/// </summary>
public sealed record RestoreFromSnapshotOperationRequest
{
    public required XAmzTargetRestoreFromSnapshot XAmzTarget { get; init; }
}
