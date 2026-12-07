using AmazonDirectoryService.Core.Models;
using AmazonDirectoryService.Servers;

namespace AmazonDirectoryService;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate DefaultAwsDirectoryServiceGroupmembershipsApi(string path) =>
        _options.DefaultAwsDirectoryServiceGroupmembershipsApi.Resolve(_environment, path);
}
