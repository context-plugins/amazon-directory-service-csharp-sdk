using AmazonDirectoryService.Models;

namespace AmazonDirectoryService.Requests.Groups;

/// <summary>
/// The inputs of the DeleteGroup operation.
/// </summary>
public sealed record DeleteGroupRequest
{
    /// <summary>
    /// The identifier (ID) of the directory that's associated with the group.
    /// </summary>
    public required string DirectoryId { get; init; }

    public GroupsDeleteGroupRequest? Body { get; init; }
}
