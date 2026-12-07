using AmazonDirectoryService.Models;

namespace AmazonDirectoryService.Requests.Users;

/// <summary>
/// The inputs of the DescribeUser operation.
/// </summary>
public sealed record DescribeUserRequest
{
    /// <summary>
    /// The identifier (ID) of the directory that's associated with the user.
    /// </summary>
    public required string DirectoryId { get; init; }

    public UsersDescribeUserRequest? Body { get; init; }
}
