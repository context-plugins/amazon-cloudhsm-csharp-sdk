using AmazonCloudhsm.Core;
using AmazonCloudhsm.Core.Authentication;
using AmazonCloudhsm.Core.Authentication.ApiKey;

namespace AmazonCloudhsm;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonCloudhsmClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_CLOUDHSM_SIGV4"));
    }
}
