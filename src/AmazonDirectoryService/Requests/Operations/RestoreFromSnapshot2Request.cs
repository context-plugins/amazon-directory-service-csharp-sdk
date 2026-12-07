using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.Operations;

/// <summary>
/// The inputs of the RestoreFromSnapshot2 operation.
/// </summary>
public sealed record RestoreFromSnapshot2Request
{
    public required XAmzTargetRestoreFromSnapshot XAmzTarget { get; init; }
}
