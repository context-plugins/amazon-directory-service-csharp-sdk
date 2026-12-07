using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the RemoveTagsFromResource operation.
/// </summary>
public sealed record RemoveTagsFromResourceOperationRequest
{
    public required XAmzTargetRemoveTagsFromResource XAmzTarget { get; init; }
}
