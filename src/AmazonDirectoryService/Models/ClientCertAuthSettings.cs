using System.Text.Json.Serialization;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Models;

public record ClientCertAuthSettings
{
    /// <summary>
    /// Specifies the URL of the default OCSP server used to check for revocation status. A secondary value to any OCSP address found in the AIA extension of the user certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OCSPUrl")]
    public string? OcspUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
