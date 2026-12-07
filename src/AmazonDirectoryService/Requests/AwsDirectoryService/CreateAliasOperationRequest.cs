using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the CreateAlias operation.
/// </summary>
public sealed record CreateAliasOperationRequest
{
    public required XAmzTargetCreateAlias XAmzTarget { get; init; }
}
