using System.Numerics;
using MoonTools.ECS;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Relations;


namespace SpotlightGameJam2025;

/// <summary>
/// Sets the TransformMatrixComponent component for entities in the world.
/// </summary>
[DoNotPause]
public sealed class TransformSystem : MoonTools.ECS.System
{
    readonly Filter _filter;

    public TransformSystem(
        World world
    ) : base(world)
    {
        _filter = FilterBuilder
            .Include<Transform>()
            .Include<TransformMatrix>()
            .Build();
    }

    public override void Update(TimeSpan elapsedTime)
    {
        // Consider the following scene hierarchy...
        // A
        // |__ B
        //   |__ C
        //   |__ D
        // E
        // |__ F
        // G
        // |__ H

        // All entities, A to H will be present in the filter and we process them in that order (A, B, C, D, E, F, G, H)

        // Normal foreach iteration starts with entities added to the world last (H) going towards entities added to the world first (A).
        // As we need to ensure parent transforms are updated before child transforms, we use an old Skool for loop.

        // A is a root entity so there will be NO InRelation, the TransformMatrixComponent will be the result of A's TransformComponent.

        // Next we process B, it DOES have an InRelation to a parent (A) so the TransformMatrixComponent will be the result of 
        // B's TramsformComponent multipled by A's TransformMatrixComponent (in that order).

        // Next we process C, it DOES have an InRelation to a parent (B) so the TransformMatrixComponent will be the result of 
        // C's TransformComponent multipled by B's TransformMatrixComponent (in that order).

        // ...and so on...

        var count = _filter.Count;
        for (var i = 0; i < count; i++)
        {
            var entity = _filter.NthEntity(i);

            ref readonly var transform = ref Get<Transform>(entity);
            var localMatrix = Matrix3x2.CreateScale(transform.Scale) * Matrix3x2.CreateRotation(transform.Rotation) * Matrix3x2.CreateTranslation(transform.Position);

            if (!HasInRelation<TransformParentChildRelation>(entity))
            {
                Set(entity, new TransformMatrix
                {
                    Value = localMatrix
                });
                continue;
            }

            // Children can only have one transform parent so get the singleton / first
            var parent = InRelationSingleton<TransformParentChildRelation>(entity);
            ref readonly var parentTransformMatrix = ref Get<TransformMatrix>(parent);

            Set(entity, new TransformMatrix
            {
                Value = localMatrix * parentTransformMatrix.Value
            });
        }
    }
}
