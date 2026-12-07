using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the ListSchemaExtensions operation.
/// </summary>
public sealed record ListSchemaExtensionsOperationRequest
{
    public required XAmzTargetListSchemaExtensions XAmzTarget { get; init; }
}
