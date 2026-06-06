using Microsoft.Extensions.Configuration;

namespace YTDAkademi.Services
{
    public sealed class GoogleOAuthSettings
    {
        public const string DefaultRemoteCallbackPath = "/signin-google";

        public string ClientId { get; init; } = string.Empty;
        public string ClientSecret { get; init; } = string.Empty;
        public string RemoteCallbackPath { get; init; } = DefaultRemoteCallbackPath;
        public string? ClientIdSource { get; init; }
        public string? ClientSecretSource { get; init; }

        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(ClientId) &&
            !string.IsNullOrWhiteSpace(ClientSecret);

        public static GoogleOAuthSettings FromConfiguration(IConfiguration configuration)
        {
            var clientId = FirstConfiguredValue(configuration,
                "Google:ClientId",
                "Authentication:Google:ClientId",
                "GOOGLE_CLIENT_ID",
                "GOOGLE_OAUTH_CLIENT_ID");

            var clientSecret = FirstConfiguredValue(configuration,
                "Google:ClientSecret",
                "Authentication:Google:ClientSecret",
                "GOOGLE_CLIENT_SECRET",
                "GOOGLE_OAUTH_CLIENT_SECRET");

            var callbackPath = FirstConfiguredValue(configuration,
                "Google:RemoteCallbackPath",
                "Authentication:Google:RemoteCallbackPath",
                "GOOGLE_REMOTE_CALLBACK_PATH",
                "GOOGLE_OAUTH_CALLBACK_PATH");

            return new GoogleOAuthSettings
            {
                ClientId = clientId.Value,
                ClientSecret = clientSecret.Value,
                RemoteCallbackPath = string.IsNullOrWhiteSpace(callbackPath.Value)
                    ? DefaultRemoteCallbackPath
                    : callbackPath.Value,
                ClientIdSource = clientId.Source,
                ClientSecretSource = clientSecret.Source
            };
        }

        private static (string Value, string? Source) FirstConfiguredValue(
            IConfiguration configuration,
            params string[] keys)
        {
            foreach (var key in keys)
            {
                var value = configuration[key];
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return (value, key);
                }
            }

            return (string.Empty, null);
        }
    }
}
