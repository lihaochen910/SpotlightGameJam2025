using System.Numerics;
using MoonTools.ECS;
using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025;

public class DamageHandleSystem : MoonTools.ECS.System {

	private readonly Filter _playerFilter;

	public DamageHandleSystem( World world ) : base( world ) {
		_playerFilter = FilterBuilder
						.Include< Player >()
						.Include< ActorSkillCardInventory >()
						.Build();
	}

	public override void Update( TimeSpan delta ) {
		var deltaTime = delta.Milliseconds / 1000f;
		foreach ( var messageTakeDamage in ReadMessages< MessageTakeDamage >() ) {
			if ( !Has< DamageReceiver >( messageTakeDamage.Target ) ) {
				continue;
			}

			var fromActorTeam = EActorTeam.Neutral;
			if ( messageTakeDamage.Source != null && Has< ActorTeam >( messageTakeDamage.Source.Value ) ) {
				fromActorTeam = Get< ActorTeam >( messageTakeDamage.Source.Value ).Value;
			}

			var targetDamageReceiver = Get< DamageReceiver >( messageTakeDamage.Target );
			if ( !targetDamageReceiver.CanReceive( fromActorTeam ) ) {
				continue;
			}

			var isFromDamageZone = messageTakeDamage.Source != null && Has< DeadZone >( messageTakeDamage.Source.Value );
			
			// 如果目标已经有DamageTaken, 则不继续处理
			DamageTaken damageTaken = default;
			if ( Has< DamageTaken >( messageTakeDamage.Target ) ) {
				damageTaken = Get< DamageTaken >( messageTakeDamage.Target );
			}

			var damageApplied = messageTakeDamage.DamageInfo.Damage;
			if ( Has< SpriteGlitch >( messageTakeDamage.Target ) && !isFromDamageZone ) {
				ref var spriteGlitch = ref Get< SpriteGlitch >( messageTakeDamage.Target );
				if ( spriteGlitch.IsActive() ) {
					damageApplied = 0f;
				}
			}
			
			// TODO: 支持同一帧处理多个伤害?
			if ( Has< ActorHealth >( messageTakeDamage.Target ) ) {
				ref var targetActorHealth = ref Get< ActorHealth >( messageTakeDamage.Target );
				if ( !Has< HealthGlitch >( messageTakeDamage.Target ) ) {
					targetActorHealth.Value = Math.Clamp( 
						targetActorHealth.Value - damageApplied,
						0,
						targetActorHealth.MaxValue );
				}
				else {
					targetActorHealth.Value -= damageApplied;
				}

				if ( !_playerFilter.Empty && targetActorHealth.Value <= 0f ) {
					var player = _playerFilter.NthEntity( 0 );
					var playerSkillCardInventory = SkillCardHelper.GetSkillCardInventory( player, World )!;

					if ( playerSkillCardInventory.HasCard< CardFixHealthGlitch >() ) {
						if ( Has< HealthGlitch >( messageTakeDamage.Target ) ) {
							Set( messageTakeDamage.Target, new DamageTakenDeadZone() );
						}
					}
					
					if ( playerSkillCardInventory.HasCard< CardFixTPoseGlitch >() ) {
						if ( Has< TPoseGlitch >( messageTakeDamage.Target ) ) {
							Set( messageTakeDamage.Target, new DamageTakenDeadZone() );
						}
					}
				}
				
				damageTaken.Damage += damageApplied;
			}

			// apply force
			if ( Has< ArcadeRigidbody >( messageTakeDamage.Target ) ) {
				// 获取伤害源和目标的位置，用于决定X轴作用力方向
				Vector2 targetPosition = Vector2.Zero;
				Vector2 sourcePosition = Vector2.Zero;

				// 获取目标位置
				if ( Has< Components.Transform >( messageTakeDamage.Target ) ) {
					targetPosition = Get< Components.Transform >( messageTakeDamage.Target ).Position;
				}

				// 获取伤害源位置
				if ( messageTakeDamage.Source != null &&
					 Has< Components.Transform >( messageTakeDamage.Source.Value ) ) {
					sourcePosition = Get< Components.Transform >( messageTakeDamage.Source.Value ).Position;
				}

				// 获取伤害作用力
				Vector2 damageForce = messageTakeDamage.DamageInfo.DamageForce;

				// 根据源和目标的相对位置调整X轴方向
				// 如果有伤害源，则根据源与目标的相对位置确定方向
				if ( messageTakeDamage.Source != null ) {
					// 源在目标左边，作用力向+X轴
					// 源在目标右边，作用力向-X轴
					float directionX = sourcePosition.X < targetPosition.X ? 1.0f : -1.0f;

					// 保持原有作用力的大小，只调整方向
					damageForce.X = Math.Abs( damageForce.X ) * directionX;
				}

				// 应用作用力
				ref var targetArcadeBody = ref Get< ArcadeRigidbody >( messageTakeDamage.Target );
				targetArcadeBody.AddImpulse( damageForce, deltaTime );
			}

			damageTaken.DamageLevel = Math.Max( damageTaken.DamageLevel, messageTakeDamage.DamageInfo.DamageLevel );
			
			if ( isFromDamageZone ) {
				Set( messageTakeDamage.Target, new DamageTakenDeadZone() );
			}
			
			Set( messageTakeDamage.Target, damageTaken );
		}
	}
	
}
