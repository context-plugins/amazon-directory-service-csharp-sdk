using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.Operations;

/// <summary>
/// The inputs of the CreateHybridAd operation.
/// </summary>
public sealed record CreateHybridAdOperationRequest
{
    public required XAmzTargetCreateHybridAd XAmzTarget { get; init; }
}
