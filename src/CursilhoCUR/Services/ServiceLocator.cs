using Microsoft.Extensions.DependencyInjection;

namespace CursilhoCUR.Services;

public static class ServiceLocator
{
    private static IServiceProvider? _serviceProvider;

    public static void Initialize(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public static TInterface GetService<TInterface>() where TInterface : notnull
    {
        if (_serviceProvider == null)
            throw new InvalidOperationException($"ServiceLocator não foi inicializado. Nenhum serviço disponível para {typeof(TInterface).Name}.");
        return _serviceProvider.GetRequiredService<TInterface>();
    }

    public static object? GetService(Type serviceType)
    {
        return _serviceProvider?.GetService(serviceType);
    }
}