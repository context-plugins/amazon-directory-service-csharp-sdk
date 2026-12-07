using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DisableClientAuthentication operation.
/// </summary>
public sealed record DisableClientAuthenticationOperationRequest
{
    public required XAmzTargetDisableClientAuthentication XAmzTarget { get; init; }
}
