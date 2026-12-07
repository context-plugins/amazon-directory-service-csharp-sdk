using AmazonDirectoryService.Models;

namespace AmazonDirectoryService.Requests.Users;

/// <summary>
/// The inputs of the UpdateUser operation.
/// </summary>
public sealed record UpdateUserRequest
{
    /// <summary>
    /// The identifier (ID) of the directory that's associated with the user.
    /// </summary>
    public required string DirectoryId { get; init; }

    public UsersUpdateUserRequest? Body { get; init; }
}
