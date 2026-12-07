using System.Threading;
using System.Threading.Tasks;
using AmazonCloudhsm.Core.Models;

namespace AmazonCloudhsm.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
