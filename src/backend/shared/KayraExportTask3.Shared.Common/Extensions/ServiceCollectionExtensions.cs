using Microsoft.Extensions.DependencyInjection;

namespace KayraExportTask3.Shared.Common.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSharedCommon(this IServiceCollection services)
    {
        return services;
    }
}
