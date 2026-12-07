using AmazonDirectoryService.Models;

namespace AmazonDirectoryService.Requests.Users;

/// <summary>
/// The inputs of the DisableUser operation.
/// </summary>
public sealed record DisableUserRequest
{
    /// <summary>
    /// The identifier (ID) of the directory that's associated with the user.
    /// </summary>
    public required string DirectoryId { get; init; }

    public UsersDisableUserRequest? Body { get; init; }
}
