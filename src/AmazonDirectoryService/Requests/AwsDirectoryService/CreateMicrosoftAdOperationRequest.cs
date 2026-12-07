using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the CreateMicrosoftAd operation.
/// </summary>
public sealed record CreateMicrosoftAdOperationRequest
{
    public required XAmzTargetCreateMicrosoftAd XAmzTarget { get; init; }
}
