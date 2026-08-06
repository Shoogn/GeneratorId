using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GeneratorId.Core;

public static class SnowflakeIdGeneratorServiceExtensions
{
    public static IServiceCollection AddSnowflakeIdGeneratorId(this IServiceCollection services,
            Action<GeneratorIdOptions> setupAction)
    {
        if (services == null)
        {
            throw new ArgumentNullException(nameof(services));
        }

        if (setupAction == null)
        {
            throw new ArgumentNullException(nameof(setupAction));
        }

        services.TryAddScoped<ISnowflakeIdGenerator, SnowflakeIdGenerator>();
        services.Configure(setupAction);
        return services;
    }
}
