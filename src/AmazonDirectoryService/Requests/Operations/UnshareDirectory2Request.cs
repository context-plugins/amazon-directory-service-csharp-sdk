using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.Operations;

/// <summary>
/// The inputs of the UnshareDirectory2 operation.
/// </summary>
public sealed record UnshareDirectory2Request
{
    public required XAmzTargetUnshareDirectory XAmzTarget { get; init; }
}
