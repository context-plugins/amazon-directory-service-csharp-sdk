using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DeregisterEventTopic operation.
/// </summary>
public sealed record DeregisterEventTopicOperationRequest
{
    public required XAmzTargetDeregisterEventTopic XAmzTarget { get; init; }
}
