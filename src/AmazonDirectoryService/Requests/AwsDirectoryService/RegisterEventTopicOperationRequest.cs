using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the RegisterEventTopic operation.
/// </summary>
public sealed record RegisterEventTopicOperationRequest
{
    public required XAmzTargetRegisterEventTopic XAmzTarget { get; init; }
}
