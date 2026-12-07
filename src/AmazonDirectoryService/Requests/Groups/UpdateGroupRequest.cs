using AmazonDirectoryService.Models;

namespace AmazonDirectoryService.Requests.Groups;

/// <summary>
/// The inputs of the UpdateGroup operation.
/// </summary>
public sealed record UpdateGroupRequest
{
    /// <summary>
    /// The identifier (ID) of the directory that's associated with the group.
    /// </summary>
    public required string DirectoryId { get; init; }

    public GroupsUpdateGroupRequest? Body { get; init; }
}
