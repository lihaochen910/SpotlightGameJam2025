using System;
using System.Runtime.CompilerServices;


namespace MoonTools.ECS;

public abstract class System : Manipulator
{
	protected System(World world) : base(world) { }

	public abstract void Update(TimeSpan delta);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	protected ReadOnlySpan<T> ReadMessages<T>() where T : unmanaged => World.ReadMessages<T>();

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	protected T ReadMessage<T>() where T : unmanaged => World.ReadMessage<T>();

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	protected bool SomeMessage<T>() where T : unmanaged => World.SomeMessage<T>();

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	protected void Send<T>(T message) where T : unmanaged => World.Send(message);
}
