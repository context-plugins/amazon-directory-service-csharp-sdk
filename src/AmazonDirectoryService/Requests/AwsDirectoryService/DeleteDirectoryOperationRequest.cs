using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DeleteDirectory operation.
/// </summary>
public sealed record DeleteDirectoryOperationRequest
{
    public required XAmzTargetDeleteDirectory XAmzTarget { get; init; }
}
