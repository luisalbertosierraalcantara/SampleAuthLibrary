using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace SampleAuthLibrary;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSampleAuthLibrary(this IServiceCollection services)
    {
        ServiceCollectionDescriptorExtensions.TryAddScoped<IAuthService, AuthService>(services);
        return services;
    }
}
