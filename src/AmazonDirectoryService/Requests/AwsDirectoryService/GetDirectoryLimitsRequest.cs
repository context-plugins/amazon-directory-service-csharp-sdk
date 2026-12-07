using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the GetDirectoryLimits operation.
/// </summary>
public sealed record GetDirectoryLimitsRequest
{
    public required XAmzTargetGetDirectoryLimits XAmzTarget { get; init; }
}
