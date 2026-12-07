using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DescribeUpdateDirectory operation.
/// </summary>
public sealed record DescribeUpdateDirectoryOperationRequest
{
    public required XAmzTargetDescribeUpdateDirectory XAmzTarget { get; init; }
}
