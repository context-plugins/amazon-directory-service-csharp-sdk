using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DescribeSettings operation.
/// </summary>
public sealed record DescribeSettingsOperationRequest
{
    public required XAmzTargetDescribeSettings XAmzTarget { get; init; }
}
