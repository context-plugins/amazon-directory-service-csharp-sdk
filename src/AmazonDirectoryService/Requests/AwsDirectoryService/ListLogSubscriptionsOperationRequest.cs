using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the ListLogSubscriptions operation.
/// </summary>
public sealed record ListLogSubscriptionsOperationRequest
{
    public required XAmzTargetListLogSubscriptions XAmzTarget { get; init; }
}
