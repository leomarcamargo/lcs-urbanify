using Medallion.Threading;
using Medallion.Threading.Redis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using StackExchange.Redis;

namespace Rotamo.Infrastructure.CrossCutting.Redis.Extensions;

/// <summary>Registration of the Redis-backed distributed lock.</summary>
public static class RedisServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="IDistributedLockProvider"/> backed by <see cref="RedisDistributedSynchronizationProvider"/>.
    /// It reuses the <see cref="IConnectionMultiplexer"/> that the Aspire Redis client integration
    /// (<c>AddRedisClient</c>) already registered, so the service must call that first.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddRedisDistributedLock(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddSingleton<IDistributedLockProvider>(serviceProvider =>
            new RedisDistributedSynchronizationProvider(
                serviceProvider.GetRequiredService<IConnectionMultiplexer>().GetDatabase()));

        return services;
    }
}
