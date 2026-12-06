using System.Threading;
using System.Threading.Tasks;
using AktaPro.Core.Models;

namespace AktaPro.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
