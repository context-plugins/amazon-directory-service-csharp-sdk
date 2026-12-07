using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the ShareDirectory operation.
/// </summary>
public sealed record ShareDirectoryOperationRequest
{
    public required XAmzTargetShareDirectory XAmzTarget { get; init; }
}
