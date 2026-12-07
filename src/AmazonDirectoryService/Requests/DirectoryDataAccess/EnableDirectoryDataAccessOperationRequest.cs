using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.DirectoryDataAccess;

/// <summary>
/// The inputs of the EnableDirectoryDataAccess operation.
/// </summary>
public sealed record EnableDirectoryDataAccessOperationRequest
{
    public required XAmzTargetEnableDirectoryDataAccess XAmzTarget { get; init; }
}
