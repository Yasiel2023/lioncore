namespace API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        // No need to register middleware as services
        // Middleware is registered in Program.cs using app.UseMiddleware<T>()
        return services;
    }
}
