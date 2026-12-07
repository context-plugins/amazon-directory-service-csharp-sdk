using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the AcceptSharedDirectory operation.
/// </summary>
public sealed record AcceptSharedDirectoryOperationRequest
{
    public required XAmzTargetAwsDirectoryServiceAwsDirectoryServiceApi XAmzTarget { get; init; }
}
