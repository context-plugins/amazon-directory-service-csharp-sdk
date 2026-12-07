using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the EnableLdaps operation.
/// </summary>
public sealed record EnableLdapsOperationRequest
{
    public required XAmzTargetEnableLdaps XAmzTarget { get; init; }
}
