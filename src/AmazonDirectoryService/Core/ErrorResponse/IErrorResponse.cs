using System.Threading;
using System.Threading.Tasks;
using AmazonDirectoryService.Core.Models;

namespace AmazonDirectoryService.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
