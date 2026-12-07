using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DeleteLogSubscription operation.
/// </summary>
public sealed record DeleteLogSubscriptionOperationRequest
{
    public required XAmzTargetDeleteLogSubscription XAmzTarget { get; init; }
}
