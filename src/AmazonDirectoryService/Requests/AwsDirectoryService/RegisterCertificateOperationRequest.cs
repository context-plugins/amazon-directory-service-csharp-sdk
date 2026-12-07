using AmazonDirectoryService.Models.Enums;

namespace AmazonDirectoryService.Requests.AwsDirectoryService;

/// <summary>
/// The inputs of the RegisterCertificate operation.
/// </summary>
public sealed record RegisterCertificateOperationRequest
{
    public required XAmzTargetRegisterCertificate XAmzTarget { get; init; }
}
