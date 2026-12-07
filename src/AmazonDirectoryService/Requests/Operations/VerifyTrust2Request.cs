using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.Operations;

/// <summary>
/// The inputs of the VerifyTrust2 operation.
/// </summary>
public sealed record VerifyTrust2Request
{
    public required XAmzTargetVerifyTrust XAmzTarget { get; init; }
}
