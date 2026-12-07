using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.DirectoryDataAccess;

/// <summary>
/// The inputs of the DescribeDirectoryDataAccess operation.
/// </summary>
public sealed record DescribeDirectoryDataAccessOperationRequest
{
    public required XAmzTargetAwsDirectoryServiceDirectoryDataAccessApi XAmzTarget { get; init; }
}
