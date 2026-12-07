using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DescribeDirectories operation.
/// </summary>
public sealed record DescribeDirectoriesOperationRequest
{
    public required XAmzTargetDescribeDirectories XAmzTarget { get; init; }
}
