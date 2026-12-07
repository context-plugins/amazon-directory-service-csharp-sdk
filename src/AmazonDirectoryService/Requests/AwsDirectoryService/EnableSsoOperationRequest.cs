using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the EnableSso operation.
/// </summary>
public sealed record EnableSsoOperationRequest
{
    public required XAmzTargetEnableSso XAmzTarget { get; init; }
}
