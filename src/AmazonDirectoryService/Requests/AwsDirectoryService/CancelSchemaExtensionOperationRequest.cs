using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the CancelSchemaExtension operation.
/// </summary>
public sealed record CancelSchemaExtensionOperationRequest
{
    public required XAmzTargetCancelSchemaExtension XAmzTarget { get; init; }
}
