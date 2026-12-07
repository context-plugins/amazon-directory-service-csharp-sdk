using AmazonDirectoryService.Models;

namespace AmazonDirectoryService.Requests.Groups;

/// <summary>
/// The inputs of the DescribeGroup operation.
/// </summary>
public sealed record DescribeGroupRequest
{
    /// <summary>
    /// The Identifier (ID) of the directory associated with the group.
    /// </summary>
    public required string DirectoryId { get; init; }

    public GroupsDescribeGroupRequest? Body { get; init; }
}
