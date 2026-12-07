using AmazonDirectoryService.Models;

namespace AmazonDirectoryService.Requests.Groupmemberships;

/// <summary>
/// The inputs of the RemoveGroupMember operation.
/// </summary>
public sealed record RemoveGroupMemberRequest
{
    /// <summary>
    /// The identifier (ID) of the directory that's associated with the member.
    /// </summary>
    public required string DirectoryId { get; init; }

    public GroupMembershipsRemoveGroupMemberRequest? Body { get; init; }
}
