using AmazonDirectoryService.Models;

namespace AmazonDirectoryService.Requests.Users;

/// <summary>
/// The inputs of the ListUsers operation.
/// </summary>
public sealed record ListUsersRequest
{
    /// <summary>
    /// The identifier (ID) of the directory that's associated with the user.
    /// </summary>
    public required string DirectoryId { get; init; }

    public UsersListUsersRequest? Body { get; init; }
}
