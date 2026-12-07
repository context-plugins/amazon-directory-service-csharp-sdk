using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DescribeEventTopics operation.
/// </summary>
public sealed record DescribeEventTopicsOperationRequest
{
    public required XAmzTargetDescribeEventTopics XAmzTarget { get; init; }
}
