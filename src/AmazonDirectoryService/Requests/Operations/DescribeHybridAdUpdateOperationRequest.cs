using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.Operations;

/// <summary>
/// The inputs of the DescribeHybridAdUpdate operation.
/// </summary>
public sealed record DescribeHybridAdUpdateOperationRequest
{
    public required XAmzTargetDescribeHybridAdUpdate XAmzTarget { get; init; }
}
