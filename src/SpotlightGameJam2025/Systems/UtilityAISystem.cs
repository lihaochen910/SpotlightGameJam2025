using System.Numerics;
using MoonTools.ECS;
using SpotlightGameJam2025.AI;
using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025;

/// <summary>
/// Updates all entities with UtilityAI controllers
/// </summary>
public sealed class UtilityAISystem : MoonTools.ECS.System {
    
    private readonly Filter _aiEntityFilter;
    private readonly Filter _playerFilter;
    
    public UtilityAISystem(World world) : base(world) {
        _aiEntityFilter = FilterBuilder
            .Include<UtilityAIController>()
            .Include<Transform>()
            .Exclude<PendingDestroy>()
            .Build();
            
        _playerFilter = FilterBuilder
            .Include<Player>()
            .Include<Transform>()
            .Build();
    }

    public override void Update( TimeSpan delta ) {
        float deltaTime = ( float )delta.TotalSeconds;

        // Find player entity
        Entity? playerEntity = _playerFilter.Empty ? null : _playerFilter.NthEntity( 0 );

        foreach ( var entity in _aiEntityFilter.Entities ) {
            ref var aiController = ref Get< UtilityAIController >( entity );

            // Update timer
            aiController.ElapsedTime -= deltaTime;

            // Only tick AI at specified intervals
            if ( aiController.ElapsedTime <= 0f ) {
                aiController.ElapsedTime += aiController.UpdatePeriod;

                // Build context
                var context = BuildAIContext( entity, World, playerEntity );
                var ai = RefValueStorage< UtilityAI< AIContext > >.GetValue( aiController.Id );
                var newAction = ai.RootReasoner.Select( context );
                if ( newAction != null ) {
                    // Check if we have a current action tracked
                    bool hasCurrentAction = Has< AIActionRef >( entity );
                    IAction< AIContext > previousAction = null;
                    
                    if ( hasCurrentAction ) {
                        ref var currentActionComponent = ref Get< AIActionRef >( entity );
                        previousAction =  RefValueStorage< object >.GetValue( currentActionComponent.ActionId ) as IAction< AIContext >;
                    }
                    
                    // Check if action changed
                    bool actionChanged = previousAction != newAction;
                    if ( actionChanged ) {
                        // Call EndExecute on previous action
                        if ( previousAction != null ) {
                            previousAction.EndExecute( context );
                        }
                        
                        // Call BeginExecute on new action
                        newAction.BeginExecute( context );
                        
                        // Store new current action
                        var newActionId = RefValueStorage< object >.GetID( newAction );
                        Set( entity, new AIActionRef( newActionId ) );
                    }
                    
                    // Always call Execute on current action
                    newAction.Execute( context );
                }
            }
        }
    }

    /// <summary>
    /// Builds AI context with all necessary information
    /// </summary>
    public static AIContext BuildAIContext(Entity entity, World world, Entity? playerEntity) {
        var context = new AIContext(entity, world);
        
        // Player information
        if (playerEntity.HasValue) {
            context.PlayerEntity = playerEntity.Value;
            
            ref var selfTransform = ref world.Get<Transform>(entity);
            ref var playerTransform = ref world.Get<Transform>(playerEntity.Value);
            
            Vector2 toPlayer = playerTransform.Position - selfTransform.Position;
            context.DistanceToPlayer = toPlayer.Length();
            context.DirectionToPlayer = context.DistanceToPlayer > 0 
                ? Vector2.Normalize(toPlayer) 
                : Vector2.Zero;
            
            // Simple line-of-sight check (can be improved with raycasting)
            context.CanSeePlayer = context.DistanceToPlayer < 300f;
        }
        
        // Health information
        if (world.Has<ActorHealth>(entity)) {
            ref var health = ref world.Get<ActorHealth>(entity);
            context.Health = health.Value;
            context.MaxHealth = health.MaxValue;
        }
        
        // Ground check (simplified - check if has ArcadeRigidbody and velocity.Y is near zero)
        if (world.Has<ArcadeRigidbody>(entity)) {
            ref var rigidbody = ref world.Get<ArcadeRigidbody>(entity);
            context.IsGrounded = Math.Abs(rigidbody.Velocity.Y) < 0.1f;
        }
        
        // Platform edge detection (simplified)
        // You can implement proper edge detection based on your collision system
        context.DistanceToPlatformEdge = 50f; // Default safe distance
        
        return context;
    }
}
