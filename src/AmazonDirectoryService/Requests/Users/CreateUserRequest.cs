using AmazonDirectoryService.Models;

namespace AmazonDirectoryService.Requests.Users;

/// <summary>
/// The inputs of the CreateUser operation.
/// </summary>
public sealed record CreateUserRequest
{
    /// <summary>
    /// The identifier (ID) of the directory that’s associated with the user.
    /// </summary>
    public required string DirectoryId { get; init; }

    public UsersCreateUserRequest? Body { get; init; }
}
