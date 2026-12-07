using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DescribeLdapsSettings operation.
/// </summary>
public sealed record DescribeLdapsSettingsOperationRequest
{
    public required XAmzTargetDescribeLdapsSettings XAmzTarget { get; init; }
}
