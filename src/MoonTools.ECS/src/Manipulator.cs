using System.Runtime.CompilerServices;


namespace MoonTools.ECS;

public abstract class Manipulator : EntityComponentReader
{
	public Manipulator(World world) : base(world)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	protected Entity CreateEntity(string tag = "") => World.CreateEntity(tag);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	protected void Tag(Entity entity, string tag) => World.Tag(entity, tag);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	protected void Set<TComponent>(in Entity entity, in TComponent component) where TComponent : unmanaged => World.Set<TComponent>(entity, component);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	protected void Remove<TComponent>(in Entity entity) where TComponent : unmanaged => World.Remove<TComponent>(entity);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	protected void Relate<TRelationKind>(in Entity entityA, in Entity entityB, TRelationKind relationData) where TRelationKind : unmanaged => World.Relate(entityA, entityB, relationData);
	protected void Unrelate<TRelationKind>(in Entity entityA, in Entity entityB) where TRelationKind : unmanaged => World.Unrelate<TRelationKind>(entityA, entityB);
	protected void UnrelateAll<TRelationKind>(in Entity entity) where TRelationKind : unmanaged => World.UnrelateAll<TRelationKind>(entity);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	protected void Destroy(in Entity entity) => World.Destroy(entity);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	protected void Send<TMessage>(in TMessage message) where TMessage : unmanaged => World.Send(message);
}
