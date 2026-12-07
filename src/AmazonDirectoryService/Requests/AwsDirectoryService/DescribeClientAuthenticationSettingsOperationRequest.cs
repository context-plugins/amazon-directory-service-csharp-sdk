using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DescribeClientAuthenticationSettings operation.
/// </summary>
public sealed record DescribeClientAuthenticationSettingsOperationRequest
{
    public required XAmzTargetDescribeClientAuthenticationSettings XAmzTarget { get; init; }
}
