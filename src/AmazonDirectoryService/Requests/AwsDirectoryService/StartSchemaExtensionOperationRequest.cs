using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the StartSchemaExtension operation.
/// </summary>
public sealed record StartSchemaExtensionOperationRequest
{
    public required XAmzTargetStartSchemaExtension XAmzTarget { get; init; }
}
