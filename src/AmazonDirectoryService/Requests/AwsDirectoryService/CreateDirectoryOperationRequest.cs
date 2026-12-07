using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the CreateDirectory operation.
/// </summary>
public sealed record CreateDirectoryOperationRequest
{
    public required XAmzTargetCreateDirectory XAmzTarget { get; init; }
}
