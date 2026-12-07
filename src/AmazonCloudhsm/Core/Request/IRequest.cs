using System.Net.Http;

namespace AmazonCloudhsm.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
