using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the AddTagsToResource operation.
/// </summary>
public sealed record AddTagsToResourceOperationRequest
{
    public required XAmzTargetAddTagsToResource XAmzTarget { get; init; }
}
