using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the ListCertificates operation.
/// </summary>
public sealed record ListCertificatesOperationRequest
{
    public required XAmzTargetListCertificates XAmzTarget { get; init; }
}
