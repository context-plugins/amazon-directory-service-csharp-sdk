using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the CreateLogSubscription operation.
/// </summary>
public sealed record CreateLogSubscriptionOperationRequest
{
    public required XAmzTargetCreateLogSubscription XAmzTarget { get; init; }
}
