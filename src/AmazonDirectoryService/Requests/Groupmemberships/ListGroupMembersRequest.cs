using AmazonDirectoryService.Models;

namespace AmazonDirectoryService.Requests.Groupmemberships;

/// <summary>
/// The inputs of the ListGroupMembers operation.
/// </summary>
public sealed record ListGroupMembersRequest
{
    /// <summary>
    /// The identifier (ID) of the directory that's associated with the group.
    /// </summary>
    public required string DirectoryId { get; init; }

    public GroupMembershipsListGroupMembersRequest? Body { get; init; }
}
