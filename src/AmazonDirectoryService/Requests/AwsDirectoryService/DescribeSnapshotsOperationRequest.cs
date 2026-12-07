using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DescribeSnapshots operation.
/// </summary>
public sealed record DescribeSnapshotsOperationRequest
{
    public required XAmzTargetDescribeSnapshots XAmzTarget { get; init; }
}
