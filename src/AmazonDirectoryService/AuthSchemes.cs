using AmazonDirectoryService.Core;
using AmazonDirectoryService.Core.Authentication;
using AmazonDirectoryService.Core.Authentication.ApiKey;

namespace AmazonDirectoryService;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonDirectoryServiceClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_DIRECTORY_SERVICE_SIGV4"));
    }
}
