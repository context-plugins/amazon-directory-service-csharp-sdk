using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DescribeRegions operation.
/// </summary>
public sealed record DescribeRegionsOperationRequest
{
    public required XAmzTargetDescribeRegions XAmzTarget { get; init; }
}
