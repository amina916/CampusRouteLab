namespace CampusRouteLab.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCampusServices(this IServiceCollection services)
    {
        // Singleton
        services.AddSingleton<IStudentCatalogService, StudentCatalogService>();
        services.AddSingleton<IAppInfoService, AppInfoService>();

        // Scoped
        services.AddScoped<IRequestContextService, RequestContextService>();

        // Transient
        services.AddTransient<ITransientMarkerService, TransientMarkerService>();
        services.AddTransient<DiagnosticsReportService>();

        return services;
    }
}