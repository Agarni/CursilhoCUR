using MCC_CUR_NET9.Services;

namespace MCC_CUR_NET9.Services;

public static class ServiceLocator
{
    private static readonly Dictionary<Type, object> _services = new();

    static ServiceLocator()
    {
        // Registra os serviços como singletons
        RegisterSingleton<ICidadeService>(new CidadeService());
        RegisterSingleton<ICandidatoService>(new CandidatoService());
        RegisterSingleton<IDialogService>(new DialogService());
    }

    public static void RegisterSingleton<TInterface>(object implementation)
    {
        _services[typeof(TInterface)] = implementation;
    }

    public static TInterface GetService<TInterface>()
    {
        if (_services.TryGetValue(typeof(TInterface), out var service))
        {
            return (TInterface)service;
        }
        
        throw new InvalidOperationException($"Service {typeof(TInterface).Name} not registered");
    }

    public static object? GetService(Type serviceType)
    {
        _services.TryGetValue(serviceType, out var service);
        return service;
    }
}