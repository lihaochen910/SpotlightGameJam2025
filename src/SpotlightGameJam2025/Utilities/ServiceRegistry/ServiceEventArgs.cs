namespace Foster.Framework;

public class ServiceEventArgs : EventArgs
{
	public ServiceEventArgs(Type serviceType, object serviceInstance)
	{
		ServiceType = serviceType;
		Instance = serviceInstance;
	}

	public Type ServiceType { get; }

	public object Instance { get; }
}