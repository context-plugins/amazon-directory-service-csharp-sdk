using AmazonDirectoryService.Models;

namespace AmazonDirectoryService.Requests.Groupmemberships;

/// <summary>
/// The inputs of the ListGroupsForMember operation.
/// </summary>
public sealed record ListGroupsForMemberRequest
{
    /// <summary>
    /// The identifier (ID) of the directory that's associated with the member.
    /// </summary>
    public required string DirectoryId { get; init; }

    public GroupMembershipsListGroupsForMemberRequest? Body { get; init; }
}
