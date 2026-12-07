using AmazonDirectoryService.Models;

namespace AmazonDirectoryService.Requests.Groups;

/// <summary>
/// The inputs of the SearchGroups operation.
/// </summary>
public sealed record SearchGroupsRequest
{
    /// <summary>
    /// The identifier (ID) of the directory that's associated with the group.
    /// </summary>
    public required string DirectoryId { get; init; }

    public GroupsSearchGroupsRequest? Body { get; init; }
}
