using AktaPro.Core;
using AktaPro.Core.Authentication;
using AktaPro.Core.Authentication.ApiKey;

namespace AktaPro;

internal sealed class AuthSchemes
{
    public IAuthScheme XApiKeyAuth { get; }

    public AuthSchemes(AktaProClientOptions options)
    {
        XApiKeyAuth =
            ApiKeyHeaderScheme.Create(
                "XApiKeyAuth",
                "x-api-key",
                options.XApiKeyAuthProvider,
                options.XApiKeyAuth ?? EnvironmentVariables.Get("AKTA_PRO_XAPI_KEY_AUTH"));
    }
}
