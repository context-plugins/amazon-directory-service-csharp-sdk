using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the CreateComputer operation.
/// </summary>
public sealed record CreateComputerOperationRequest
{
    public required XAmzTargetCreateComputer XAmzTarget { get; init; }
}
