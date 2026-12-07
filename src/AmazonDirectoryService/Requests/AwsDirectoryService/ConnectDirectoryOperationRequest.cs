using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the ConnectDirectory operation.
/// </summary>
public sealed record ConnectDirectoryOperationRequest
{
    public required XAmzTargetConnectDirectory XAmzTarget { get; init; }
}
