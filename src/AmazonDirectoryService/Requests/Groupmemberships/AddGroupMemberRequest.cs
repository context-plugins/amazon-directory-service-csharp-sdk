using AmazonDirectoryService.Models;

namespace AmazonDirectoryService.Requests.Groupmemberships;

/// <summary>
/// The inputs of the AddGroupMember operation.
/// </summary>
public sealed record AddGroupMemberRequest
{
    /// <summary>
    /// The identifier (ID) of the directory that's associated with the group.
    /// </summary>
    public required string DirectoryId { get; init; }

    public GroupMembershipsAddGroupMemberRequest? Body { get; init; }
}
