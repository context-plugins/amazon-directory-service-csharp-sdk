using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DescribeCertificate operation.
/// </summary>
public sealed record DescribeCertificateOperationRequest
{
    public required XAmzTargetDescribeCertificate XAmzTarget { get; init; }
}
