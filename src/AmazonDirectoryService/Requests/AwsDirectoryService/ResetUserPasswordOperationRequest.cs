using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the ResetUserPassword operation.
/// </summary>
public sealed record ResetUserPasswordOperationRequest
{
    public required XAmzTargetResetUserPassword XAmzTarget { get; init; }
}
