using System.Threading;
using System.Threading.Tasks;
using AmazonDms.Core.Models;

namespace AmazonDms.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
