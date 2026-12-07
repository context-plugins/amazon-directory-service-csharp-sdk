using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DescribeSharedDirectories operation.
/// </summary>
public sealed record DescribeSharedDirectoriesOperationRequest
{
    public required XAmzTargetDescribeSharedDirectories XAmzTarget { get; init; }
}
