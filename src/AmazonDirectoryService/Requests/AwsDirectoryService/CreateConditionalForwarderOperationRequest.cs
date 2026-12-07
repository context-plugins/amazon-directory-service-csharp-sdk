using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the CreateConditionalForwarder operation.
/// </summary>
public sealed record CreateConditionalForwarderOperationRequest
{
    public required XAmzTargetCreateConditionalForwarder XAmzTarget { get; init; }
}
