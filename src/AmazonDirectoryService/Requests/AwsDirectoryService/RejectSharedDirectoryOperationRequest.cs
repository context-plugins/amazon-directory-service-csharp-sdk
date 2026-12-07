using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the RejectSharedDirectory operation.
/// </summary>
public sealed record RejectSharedDirectoryOperationRequest
{
    public required XAmzTargetRejectSharedDirectory XAmzTarget { get; init; }
}
