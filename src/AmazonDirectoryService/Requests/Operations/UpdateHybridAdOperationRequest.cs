using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.Operations;

/// <summary>
/// The inputs of the UpdateHybridAd operation.
/// </summary>
public sealed record UpdateHybridAdOperationRequest
{
    public required XAmzTargetUpdateHybridAd XAmzTarget { get; init; }
}
