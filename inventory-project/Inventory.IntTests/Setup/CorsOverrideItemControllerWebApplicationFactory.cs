using Microsoft.AspNetCore.Hosting;

namespace Inventory.IntTests.Setup
{
    /// <summary>
    /// Same fakes as <see cref="ItemControllerWebApplicationFactory"/>, plus an override of the
    /// <c>Cors:AllowedOrigins</c> configuration key. <c>UseSetting</c> is applied to the host
    /// configuration before <c>builder.Build()</c>, so Program.cs sees it at service-registration time.
    /// </summary>
    public class CorsOverrideItemControllerWebApplicationFactory : ItemControllerWebApplicationFactory
    {
        public const string ConfiguredOrigins = "http://203.0.113.10:5173, http://example.test";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.UseSetting("Cors:AllowedOrigins", ConfiguredOrigins);
        }
    }
}
