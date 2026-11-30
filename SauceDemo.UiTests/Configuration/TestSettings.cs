using Microsoft.Extensions.Configuration;

namespace SauceDemo.UiTests.Configuration
{
    public static class TestSettings
    {
        private const string EnvironmentVariablePrefix = "UITESTS_";
        private const string EnvironmentNameVariable = "TEST_ENV";

        private static readonly IConfigurationRoot Configuration = BuildConfiguration();

        public static string BaseUrl { get; } = NormalizeBaseUrl(Require("BaseUrl"));
        public static string InventoryPath { get; } = Require("Paths:Inventory");
        public static string CartPath { get; } = Require("Paths:Cart");
        public static string ValidUsername { get; } = Require("Users:Valid:Username");
        public static string ValidPassword { get; } = Require("Users:Valid:Password");
        public static string InvalidUsername { get; } = Require("Users:Invalid:Username");
        public static string ErrorMessage { get; } = Require("Messages:InvalidLogin");

        private static IConfigurationRoot BuildConfiguration()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false);

            var environment = Environment.GetEnvironmentVariable(EnvironmentNameVariable);
            if (!string.IsNullOrWhiteSpace(environment))
            {
                builder.AddJsonFile($"appsettings.{environment}.json", optional: true);
            }

            return builder
                .AddEnvironmentVariables(EnvironmentVariablePrefix)
                .Build();
        }

        private static string Require(string key) =>
            Configuration[key] is { Length: > 0 } value
                ? value
                : throw new InvalidOperationException(
                    $"Missing test configuration value '{key}'. Set it in appsettings.json or via " +
                    $"{EnvironmentVariablePrefix}{key.Replace(":", "__")}.");

        private static string NormalizeBaseUrl(string url) =>
            url.EndsWith('/') ? url : url + "/";
    }
}