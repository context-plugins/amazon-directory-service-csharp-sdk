using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DisableSso operation.
/// </summary>
public sealed record DisableSsoOperationRequest
{
    public required XAmzTargetDisableSso XAmzTarget { get; init; }
}
