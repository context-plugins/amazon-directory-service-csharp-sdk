using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.Operations;

/// <summary>
/// The inputs of the ShareDirectory2 operation.
/// </summary>
public sealed record ShareDirectory2Request
{
    public required XAmzTargetShareDirectory XAmzTarget { get; init; }
}
