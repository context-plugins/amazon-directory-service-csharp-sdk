using AmazonDirectoryService.Servers;

namespace AmazonDirectoryService;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAwsDirectoryServiceGroupmembershipsApiOptions DefaultAwsDirectoryServiceGroupmembershipsApi { get; set; } = new();
}
