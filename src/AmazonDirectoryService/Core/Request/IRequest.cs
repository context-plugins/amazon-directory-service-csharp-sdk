using System.Net.Http;

namespace AmazonDirectoryService.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
