using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the UpdateSettings operation.
/// </summary>
public sealed record UpdateSettingsOperationRequest
{
    public required XAmzTargetUpdateSettings XAmzTarget { get; init; }
}
