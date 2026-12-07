using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DisableLdaps operation.
/// </summary>
public sealed record DisableLdapsOperationRequest
{
    public required XAmzTargetDisableLdaps XAmzTarget { get; init; }
}
