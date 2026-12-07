using AmazonDirectoryService.Models;

namespace AmazonDirectoryService.Requests.Groups;

/// <summary>
/// The inputs of the ListGroups operation.
/// </summary>
public sealed record ListGroupsRequest
{
    /// <summary>
    /// The identifier (ID) of the directory that's associated with the group.
    /// </summary>
    public required string DirectoryId { get; init; }

    public GroupsListGroupsRequest? Body { get; init; }
}
