using System.Net.Http;

namespace AmazonDms.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
