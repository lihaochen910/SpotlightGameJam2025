using System.Numerics;
using MoonTools.ECS;
using Nez;
using SpotlightGameJam2025.Components;
using BoxCollider = SpotlightGameJam2025.Components.BoxCollider;
using CircleCollider = SpotlightGameJam2025.Components.CircleCollider;


namespace SpotlightGameJam2025;

public class DamageCasterSystem : MoonTools.ECS.System {

	private Filter _filter;

	public DamageCasterSystem( World world ) : base( world ) {
		_filter = FilterBuilder
				  .Include< Components.Transform >()
				  .Include< DamageCaster >()
				  .Build();
	}

	public override void Update( TimeSpan delta ) {
		var deltaSeconds = delta.Milliseconds / 1000f;
		Collider[] results = new Collider[ 64 ];
		
		foreach ( var entity in _filter.Entities ) {
			ref var damageCaster = ref Get< DamageCaster >( entity );
			if ( !damageCaster.Enabled ) {
				continue;
			}

			// Get hit record data if it exists
            DamageCasterHitRecordData? hitRecordData = null;
			if ( Has< DamageCasterHitRecord >( entity ) ) {
				var hitRecord = Get< DamageCasterHitRecord >( entity );
				hitRecordData = hitRecord.GetData();

				// Update cooldowns for continuous damage mode
				if ( damageCaster.HitMode == EDamageCasterHitMode.ContinuousWithCooldown ) {
					hitRecordData.UpdateCooldowns( deltaSeconds );
				}
			}

			Entity? source = null;
			if ( Has< DamageCasterSource >( entity ) ) {
				source = Get< DamageCasterSource >( entity ).Source;
			}

			if ( Has< BoxCollider >( entity ) ) {
				var boxColliderComponent = Get< BoxCollider >( entity );
				var boxCollider = RefValueStorage< Nez.Collider >.GetValue( boxColliderComponent.Id );
				var rect = boxCollider.Bounds;
				var collisionCount = Physics.OverlapRectangleAll( ref rect, results, boxCollider.CollidesWithLayers );
				if ( collisionCount > 0 ) {
					for ( var i = 0; i < collisionCount; i++ ) {
						var collider = results[ i ];
						if ( collider == boxCollider ||
							 collider.Entity == source ||
							 !collider.IsEnabled ) {
							continue;
						}
						
						if ( collider.Entity != null ) {
							Entity target = collider.Entity.Value;
                            
                            // Check if we can damage this target based on hit mode
                            bool canDamage = true;

							if ( hitRecordData != null ) {
								canDamage = hitRecordData.CanDamageTarget( target, damageCaster.HitMode, damageCaster.HitCooldown );
							}

							if ( canDamage ) {
								Send( new MessageTakeDamage( source, target, damageCaster.DamageInfo ?? default ) );

								// NEW: Send hit feedback message with hit position
								Vector2 hitPosition = Vector2.Zero;
								if ( Has< Components.Transform >( target ) ) {
									hitPosition = Get< Components.Transform >( target ).Position;
								}

								Send( new MessageDamageHit( 
									source,
									entity,  // damage caster entity
									target,
									hitPosition,
									damageCaster.DamageInfo ?? default 
								) );

								// Record the hit
								hitRecordData?.RecordHit( target, damageCaster.HitMode, damageCaster.HitCooldown );
							}
						}
					}
				}
			}
			
		}
	}
	
}
