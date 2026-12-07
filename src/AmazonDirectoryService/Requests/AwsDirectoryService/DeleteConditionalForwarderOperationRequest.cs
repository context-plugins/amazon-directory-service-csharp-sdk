using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DeleteConditionalForwarder operation.
/// </summary>
public sealed record DeleteConditionalForwarderOperationRequest
{
    public required XAmzTargetDeleteConditionalForwarder XAmzTarget { get; init; }
}
