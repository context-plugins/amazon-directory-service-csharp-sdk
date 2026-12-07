using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the GetSnapshotLimits operation.
/// </summary>
public sealed record GetSnapshotLimitsOperationRequest
{
    public required XAmzTargetGetSnapshotLimits XAmzTarget { get; init; }
}
