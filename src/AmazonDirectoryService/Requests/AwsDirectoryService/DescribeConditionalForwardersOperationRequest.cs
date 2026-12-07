using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DescribeConditionalForwarders operation.
/// </summary>
public sealed record DescribeConditionalForwardersOperationRequest
{
    public required XAmzTargetDescribeConditionalForwarders XAmzTarget { get; init; }
}
