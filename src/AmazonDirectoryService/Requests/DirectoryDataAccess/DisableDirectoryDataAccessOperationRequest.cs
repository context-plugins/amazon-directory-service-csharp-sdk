using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.DirectoryDataAccess;

/// <summary>
/// The inputs of the DisableDirectoryDataAccess operation.
/// </summary>
public sealed record DisableDirectoryDataAccessOperationRequest
{
    public required XAmzTargetDisableDirectoryDataAccess XAmzTarget { get; init; }
}
