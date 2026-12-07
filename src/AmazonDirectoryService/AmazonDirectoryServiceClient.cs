using System.Net.Http;
using AmazonDirectoryService.Api;
using AmazonDirectoryService.Core;
using AmazonDirectoryService.Core.Configuration;
using AmazonDirectoryService.Core.Logging;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Directory Service. 4 operation(s).
/// </summary>
public sealed class AmazonDirectoryServiceClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonDirectoryServiceClient(HttpClient httpClient, AmazonDirectoryServiceClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonDirectoryServiceClient/2015-04-16 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2015-04-16"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_DIRECTORY_SERVICE_LOG"),
            "AmazonDirectoryServiceClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AdAssessment AdAssessment => field ??= new AdAssessment(_rawClient, _server, _auth);

    public AwsDirectoryService AwsDirectoryService => field ??= new AwsDirectoryService(_rawClient, _server, _auth);

    public CaEnrollmentPolicy CaEnrollmentPolicy => field ??= new CaEnrollmentPolicy(_rawClient, _server, _auth);

    public DirectoryDataAccess DirectoryDataAccess => field ??= new DirectoryDataAccess(_rawClient, _server, _auth);

    public Groupmemberships Groupmemberships => field ??= new Groupmemberships(_rawClient, _server, _auth);

    public Groups Groups => field ??= new Groups(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Users Users => field ??= new Users(_rawClient, _server, _auth);
}
