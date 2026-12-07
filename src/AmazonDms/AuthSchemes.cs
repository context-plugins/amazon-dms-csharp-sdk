using AmazonDms.Core;
using AmazonDms.Core.Authentication;
using AmazonDms.Core.Authentication.ApiKey;

namespace AmazonDms;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonDmsClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_DMS_SIGV4"));
    }
}
