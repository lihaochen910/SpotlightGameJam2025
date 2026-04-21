namespace Foster.Framework;

/// <summary>
/// A service registry is a <see cref="IServiceProvider"/> that provides methods to register and unregister services.
/// </summary>
public interface IServiceRegistry
{
    /// <summary>
    /// Occurs when a new service is added to the registry.
    /// </summary>
    event EventHandler<ServiceEventArgs> ServiceAdded;

    /// <summary>
    /// Occurs when a service is removed from the registry.
    /// </summary>
    event EventHandler<ServiceEventArgs> ServiceRemoved;

    /// <summary>
    /// Adds a service to this <see cref="ServiceRegistry"/>.
    /// </summary>
    /// <typeparam name="T">The type of service to add.</typeparam>
    /// <param name="service">The service to add.</param>
    /// <exception cref="ArgumentNullException">Thrown when the provided service is null.</exception>
    /// <exception cref="ArgumentException">Thrown when a service of the same type is already registered.</exception>
    void AddService<T>(T service) where T : class;

    /// <summary>
    /// Gets the service object of the specified type.
    /// </summary>
    /// <remarks>The generic type provided must match the generic type of your initial call to <see cref="AddService{T}"/></remarks>
    /// <typeparam name="T">The type of the service to retrieve.</typeparam>
    /// <returns>A service of the requested type, or [null] if not found.</returns>
    T? GetService<T>() where T : class;

    /// <summary>
    /// Removes the object providing a specified service.
    /// </summary>
    /// <remarks>The generic type provided must match the generic type of your initial call to <see cref="AddService{T}"/></remarks>
    /// <typeparam name="T">The type of the service to remove.</typeparam>
    void RemoveService<T>() where T : class;

    /// <summary>
    /// Removes the following object from services if it was registered as one.
    /// </summary>
    /// <remarks>The generic type provided must match the generic type of your initial call to <see cref="AddService{T}"/></remarks>
    /// <returns>True if the argument was a service, false otherwise</returns>
    /// <typeparam name="T">The type of the service to remove.</typeparam>
    bool RemoveService<T>(T serviceObject) where T : class;

    /// <summary>
    /// Gets the service object of the specified type, create one if it didn't exist before.
    /// </summary>
    /// <typeparam name="T">The type of the service to retrieve.</typeparam>
    T GetOrCreate<T>() where T : class, IService;
}


public class ServiceNotFoundException : Exception
{
	public ServiceNotFoundException()
	{
	}

	public ServiceNotFoundException(Type serviceType)
		: base(FormatServiceNotFoundMessage(serviceType))
	{
		ServiceType = serviceType;
	}

	public ServiceNotFoundException(Type serviceType, Exception innerException)
		: base(FormatServiceNotFoundMessage(serviceType), innerException)
	{
		ServiceType = serviceType;
	}

	public Type ServiceType { get; }

	private static string FormatServiceNotFoundMessage(Type serviceType)
	{
		return $"Service [{serviceType.Name}] not found";
	}
}


public static class ServiceRegistryExtensions
{
    /// <summary>
    /// Gets a service instance from a specified interface contract.
    /// </summary>
    /// <typeparam name="T">Type of the interface contract of the service</typeparam>
    /// <param name="registry">The registry.</param>
    /// <exception cref="ServiceNotFoundException">If the service was not found</exception>
    /// <returns>An instance of the requested service registered to this registry.</returns>
    public static T GetSafeServiceAs<T>(this IServiceRegistry registry)
        where T : class
    {
        return registry.GetService<T>() ?? throw new ServiceNotFoundException(typeof(T));
    }

    /// <summary>
    /// Gets a service instance from a specified interface contract.
    /// </summary>
    /// <typeparam name="T">Type of the interface contract of the service</typeparam>
    /// <param name="registry">The registry.</param>
    /// <param name="serviceReady">The service ready.</param>
    /// <returns>An instance of the requested service registered to this registry.</returns>
    /// <exception cref="ServiceNotFoundException">If the service was not found</exception>
    public static void GetServiceLate<T>(this IServiceRegistry registry, Action<T> serviceReady)
        where T : class
    {
        var service = registry.GetService<T>();
        if (service == null)
        {
            var deferred = new ServiceDeferredRegister<T>(registry, serviceReady);
            deferred.Register();
        }
        else
        {
            serviceReady(service);
        }
    }

    private class ServiceDeferredRegister<T>
    {
        private readonly IServiceRegistry services;
        private readonly Action<T> serviceReady;

        public ServiceDeferredRegister(IServiceRegistry registry, Action<T> serviceReady)
        {
            services = registry;
            this.serviceReady = serviceReady;
        }

        public void Register()
        {
            services.ServiceAdded += OnServiceAdded;
        }

        private void OnServiceAdded(object? sender, ServiceEventArgs args)
        {
            if (args.ServiceType == typeof(T))
            {
                serviceReady((T)args.Instance);
                services.ServiceAdded -= OnServiceAdded;
            }
        }
    }
}
