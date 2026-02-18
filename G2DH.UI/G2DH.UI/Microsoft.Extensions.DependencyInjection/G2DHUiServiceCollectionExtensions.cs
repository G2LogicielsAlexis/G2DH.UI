using G2DH.UI.Services;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class G2DHUiServiceCollectionExtensions
    {

        public static IServiceCollection AddUiShell(this IServiceCollection services, string connectionString, string appId)
        {
            services.AddScoped(sp => new AppRegistrationService(connectionString, appId));

            services.AddScoped(services => new ThemeManager(ThemeManager.GetPalettes()));
            services.AddScoped<NavManager>();

            return services;
        }
    }
}
