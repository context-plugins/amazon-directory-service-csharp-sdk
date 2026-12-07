using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the CreateTrust operation.
/// </summary>
public sealed record CreateTrustOperationRequest
{
    public required XAmzTargetCreateTrust XAmzTarget { get; init; }
}
