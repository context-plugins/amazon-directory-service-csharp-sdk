using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the UpdateConditionalForwarder operation.
/// </summary>
public sealed record UpdateConditionalForwarderOperationRequest
{
    public required XAmzTargetUpdateConditionalForwarder XAmzTarget { get; init; }
}
