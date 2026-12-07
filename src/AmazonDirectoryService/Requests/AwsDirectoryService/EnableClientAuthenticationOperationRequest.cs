using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the EnableClientAuthentication operation.
/// </summary>
public sealed record EnableClientAuthenticationOperationRequest
{
    public required XAmzTargetEnableClientAuthentication XAmzTarget { get; init; }
}
