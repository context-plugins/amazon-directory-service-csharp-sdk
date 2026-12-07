using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the DeregisterCertificate operation.
/// </summary>
public sealed record DeregisterCertificateOperationRequest
{
    public required XAmzTargetDeregisterCertificate XAmzTarget { get; init; }
}
