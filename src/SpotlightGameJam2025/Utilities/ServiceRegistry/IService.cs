namespace Foster.Framework;

public interface IService
{
	public static abstract IService NewInstance(IServiceRegistry services);
}