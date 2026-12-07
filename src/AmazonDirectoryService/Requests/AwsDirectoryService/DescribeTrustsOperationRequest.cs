using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DescribeTrusts operation.
/// </summary>
public sealed record DescribeTrustsOperationRequest
{
    public required XAmzTargetDescribeTrusts XAmzTarget { get; init; }
}
