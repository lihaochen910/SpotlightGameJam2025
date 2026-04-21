using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using Nez;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Messages;
using SpotlightGameJam2025.Relations;
using SpotlightGameJam2025.Utilities;
using BoxCollider = SpotlightGameJam2025.Components.BoxCollider;
using Transform = SpotlightGameJam2025.Components.Transform;


namespace SpotlightGameJam2025;

public sealed class PlayerLogicStateSystem : MoonTools.ECS.System {

	private readonly Filter _playerFilter;
	private readonly Filter _playerStateTransitionPendingFilter;
	private readonly Filter _playerWithoutStateFilter;
	private readonly Filter _playerDamageTakenFilter;
	private readonly Game _game;

	public PlayerLogicStateSystem( World world, IServiceRegistry serviceRegistry ) : base( world ) {
		_playerFilter = FilterBuilder
						 .Include< Player >()
						 .Include< PlayerStateController >()
						 .Exclude< PlayerStateTransitionPending >()
						 .Build();
		
		_playerStateTransitionPendingFilter = FilterBuilder
											  .Include< Player >()
											  .Include< PlayerStateController >()
											  .Include< PlayerStateTransitionPending >()
											  .Build();
		
		_playerWithoutStateFilter = FilterBuilder
									.Include< Player >()
									.Include< PlayerStateController >()
									.Exclude< PlayerState >()
									.Build();
		
		_playerDamageTakenFilter = FilterBuilder
								   .Include< PlayerStateController >()
								   .Include< PlayerState >()
								   .Include< DamageTaken >()
								   .Build();

		_game = serviceRegistry.GetService< Game >();
	}

	private Entity? FindPlayerSpriteEntity( Entity player ) {
		var relations = OutRelations< TransformParentChildRelation >( player );
		foreach ( var relation in relations ) {
			if ( Has< Components.Sprite >( relation ) ) {
				return relation;
			}
		}

		return null;
	}
	
	private Entity? FindPlayerDamageCasterEntity( Entity player ) {
		var relations = OutRelations< TransformParentChildRelation >( player );
		foreach ( var relation in relations ) {
			if ( Has< DamageCaster >( relation ) ) {
				return relation;
			}
		}

		return null;
	}

	public override void Update( TimeSpan delta ) {
		var deltaTime = delta.Milliseconds / 1000f;
		foreach ( var entity in _playerWithoutStateFilter.Entities ) {
			Set( entity, new PlayerState( EPlayerState.Idle ) );
		}
		
		// State Enter/Exit
		foreach ( var entity in _playerStateTransitionPendingFilter.Entities ) {

			ref var arcadeRigidbody = ref Get< ArcadeRigidbody >( entity );
			// ref var mover = ref Get< Mover >( entity );
			ref var movement = ref Get< ActorMovement >( entity );
			ref var damageReceiver = ref Get< DamageReceiver >( entity );

			Entity? playerSpriteEnt = FindPlayerSpriteEntity( entity );
			Entity? playerDamageEnt = FindPlayerDamageCasterEntity( entity );
			ref var damageCaster = ref Get< DamageCaster >( playerDamageEnt.Value );
			var playerDamageBoxCollider = RefValueStorage< Nez.Collider >.GetValue( Get< BoxCollider >( playerDamageEnt.Value ).Id ) as Nez.BoxCollider;
			// Components.Sprite? playerSprite = playerSpriteEntity != null ? Get< Components.Sprite >( playerSpriteEntity.Value ) : null;
			// var heroSprite = RefValueStorage< Sprite >.GetValue( playerSprite.Value.SpriteId );
			ref var spriteAnimationState = ref Get< SpriteAnimationState >( playerSpriteEnt.Value );
			var skillCardInventory = SkillCardHelper.GetSkillCardInventory( entity, World )!;
			
			ref var playerStateCurrent = ref Get< PlayerState >( entity );
			ref var playerStateTransition = ref Get< PlayerStateTransitionPending >( entity );
			if ( playerStateCurrent.Value == playerStateTransition.To &&
				 !playerStateTransition.Force ) {
				Remove< PlayerStateTransitionPending >( entity );
				continue;
			}
			
			// Exit
			switch ( playerStateCurrent.Value ) {
				case EPlayerState.Idle:
					break;
				case EPlayerState.Run:
					movement.Input = Vector2.Zero;
					break;
				case EPlayerState.Hurt:
					damageReceiver.Enabled = true;
					break;
				case EPlayerState.JumpStart:
					spriteAnimationState.AnimationSpeed = 1f;
					
					break;
				case EPlayerState.JumpTop:
					// Log.Info( $"[{_game.Frame}] JumpTop exit" );
					spriteAnimationState.AnimationSpeed = 1f;
					// rigidBody.ShouldUseGravity = true;
					break;
				case EPlayerState.JumpEnd:
					movement.Input = Vector2.Zero;
					break;
				case EPlayerState.Attack_0:
					playerDamageBoxCollider.IsEnabled = false;
					damageCaster.DisableAndClean( playerDamageEnt.Value, World );
					Remove< DamageCasterVisual >( playerDamageEnt.Value );
					break;
				case EPlayerState.AirAttack_0:
					movement.Input = Vector2.Zero;
					arcadeRigidbody.Velocity = Vector2.Zero;
					arcadeRigidbody.GravityScale = 1f;
					playerDamageBoxCollider.IsEnabled = false;
					damageCaster.DisableAndClean( playerDamageEnt.Value, World );
					Remove< DamageCasterVisual >( playerDamageEnt.Value );
					
					CameraShakeHelper.TriggerCustom( World,
						intensity: 15f,
						duration: 0.2f
					);
					break;
				case EPlayerState.AirAttack_1:
					arcadeRigidbody.GravityScale = 1f;
					playerDamageBoxCollider.IsEnabled = false;
					damageCaster.DisableAndClean( playerDamageEnt.Value, World );
					Remove< DamageCasterVisual >( playerDamageEnt.Value );
					break;
			}
			
			// Enter
			switch ( playerStateTransition.To ) {
				case EPlayerState.Idle:
					spriteAnimationState.SetAnimation( "idle", true );
					// Log.Info( "enter: idle" );
					break;
				case EPlayerState.Run:
					spriteAnimationState.SetAnimation( "run", true );
					break;
				case EPlayerState.Hurt:
					damageReceiver.Enabled = false;
					spriteAnimationState.SetAnimation( Mathf.RandomBool() ? "hit_front" : "hit_back" );
					break;
				case EPlayerState.Dying:
					arcadeRigidbody.Velocity = Vector2.Zero;
					movement.SpeedMultiplier = 0f;
					spriteAnimationState.SetAnimation( "dead" );
					break;
				case EPlayerState.Dead:
					Send( new PlayerDead( entity ) );
					break;
				case EPlayerState.JumpStart:
					// spriteAnimationState.SetAnimation( "jump_up" );
					// spriteAnimationState.AnimationTime = float.MaxValue;
					// spriteAnimationState.AnimationSpeed = 3f;
					arcadeRigidbody.AddImpulse( new Vector2( 0, -6f ), delta.Milliseconds / 1000f );
					break;
				case EPlayerState.JumpRaise:
					spriteAnimationState.SetAnimation( "jump_up", true );
					break;
				case EPlayerState.JumpTop:
					// Log.Info( $"[{_game.Frame}] JumpTop enter" );
					spriteAnimationState.SetAnimation( "jump_top" );

					spriteAnimationState.AnimationSpeed = 2f;
					// rigidBody.ShouldUseGravity = false;
					break;
				case EPlayerState.JumpDecline:
					spriteAnimationState.SetAnimation( "jump_down", true );
					break;
				case EPlayerState.JumpEnd:
					spriteAnimationState.SetAnimation( "jump_end" );
					break;
				case EPlayerState.Attack_0:
					spriteAnimationState.SetAnimation( "new_attack" );
					playerDamageBoxCollider.IsEnabled = true;
					damageCaster.Enabled = true;

					if ( skillCardInventory.HasCard< CardAttackRangeLv2 >() ) {
						Set( playerDamageEnt.Value, new DamageCasterVisual( Color.Green ) );
					}
					
					// NEW: Configure hit feedback for this attack
					Set( playerDamageEnt.Value, new HitFeedbackConfig(
						Enabled: true,
						EffectId: RefValueStorage< string >.GetID( "attack_effect" ),
						EffectOffset: Vector2.Zero,
						UseScreenShake: true,
						ScreenShakeIntensity: 5f,
						ScreenShakeDuration: 0.2f,
						ScreenShakeWithRotation: false,
						ScreenShakeOncePerFrame: true  // Only shake once even if hitting multiple enemies
					) );
					
					break;
				case EPlayerState.AirAttack_0:
					spriteAnimationState.SetAnimation( "sitAttack", loop: true );
					arcadeRigidbody.GravityScale = 3f;
					
					playerDamageBoxCollider.IsEnabled = true;
					damageCaster.Enabled = true;
					
					if ( skillCardInventory.HasCard< CardAttackRangeLv2 >() ) {
						Set( playerDamageEnt.Value, new DamageCasterVisual( Color.Orange ) );
					}
					
					// NEW: Configure hit feedback for this attack
					Set( playerDamageEnt.Value, new HitFeedbackConfig(
						Enabled: true,
						EffectId: RefValueStorage< string >.GetID( "attack_effect" ),
						EffectOffset: Vector2.Zero,
						UseScreenShake: true,
						ScreenShakeIntensity: 15f,
						ScreenShakeDuration: 0.5f,
						ScreenShakeWithRotation: false,
						ScreenShakeOncePerFrame: true  // Only shake once even if hitting multiple enemies
					) );
					break;
				case EPlayerState.AirAttack_1:
					spriteAnimationState.SetAnimation( "downAttack", loop: true );
					if ( World.Has< DamageCasterHitRecord >( entity ) ) {
						ref var hitRecord = ref World.Get< DamageCasterHitRecord >( entity );
						hitRecord.GetData().Clear();
					}
					if ( skillCardInventory.HasCard< CardAttackRangeLv2 >() ) {
						Set( playerDamageEnt.Value, new DamageCasterVisual( Color.Orange ) );
					}
					break;
			}

			playerStateCurrent.Value = playerStateTransition.To;
			
			Remove< PlayerStateTransitionPending >( entity );
		}

		if ( _playerFilter.Empty ) {
			return;
		}
		
		// Update
		var player = _playerFilter.NthEntity( 0 );
		ref var transform = ref Get< Transform >( player );
		ref var playerMovement = ref Get< ActorMovement >( player );
		ref var playerLevel = ref Get< ActorLevel >( player );
		ref var playerState = ref Get< PlayerState >( player );
		Entity? playerSpriteEntity = FindPlayerSpriteEntity( player );
		Entity? playerDamageEntity = FindPlayerDamageCasterEntity( player );
		ref var playerSpriteTransform = ref Get< Transform >( playerSpriteEntity.Value );
		ref var playerAnimationState = ref Get< SpriteAnimationState >( playerSpriteEntity.Value );
		ref var playerArcadeRigidbody = ref Get< ArcadeRigidbody >( player );
		ref var playerArcadeRigidbodyState = ref Get< ArcadeRigidbodyState >( player );
		// ref var playerMover = ref Get< Mover >( player );
		// ref var playerMoverState = ref Get< MoverState >( player );
		ref var playerFaceDirection = ref Get< ActorFaceDirection >( player );
		ref var playerDamageCaster = ref Get< DamageCaster >( playerDamageEntity.Value );
		ref var playerDamageCasterHitRecord = ref Get< DamageCasterHitRecord >( playerDamageEntity.Value );
		var playerSkillCardInventory = SkillCardHelper.GetSkillCardInventory( player, World )!;

		var moveAxisInput = Vector2.Zero;
		if ( Has< InputMoveAxis >( player ) ) {
			moveAxisInput = Get< InputMoveAxis >( player ).Value;
		}

		switch ( playerState.Value ) {
			case EPlayerState.Idle:
				if ( !playerArcadeRigidbodyState.IsCollidingBelow ) {
					PushStateTransition( player, EPlayerState.JumpDecline );
					break;
				}
				if ( Has< InputMoveAxis >( player ) ) {
					PushStateTransition( player, EPlayerState.Run );
				}
				if ( Has< InputJumpHit >( player ) &&
					 playerSkillCardInventory.HasCard< CardJumpLv1 >() ) {
					PushStateTransition( player, EPlayerState.JumpStart );
				}
				if ( Has< InputAttackHit >( player ) ) {
					PushStateTransition( player, EPlayerState.Attack_0 );
				}
				break;
			case EPlayerState.Run:
				if ( moveAxisInput.IsZero() ) {
					PushStateTransition( player, EPlayerState.Idle );
				}
				else {
					playerMovement.Input = moveAxisInput;

					var sign = MathF.Sign( moveAxisInput.X );
					sign = sign == 0 ? 1 : sign;
					SyncPlayerSpriteFace( sign, ref playerSpriteTransform );
					playerFaceDirection.Value = sign > 0 ? EActorFaceDirection.E : EActorFaceDirection.W;
				}
				if ( Has< InputJumpHit >( player ) &&
					 playerSkillCardInventory.HasCard< CardJumpLv1 >() ) {
					PushStateTransition( player, EPlayerState.JumpStart );
				}
				if ( Has< InputAttackHit >( player ) ) {
					PushStateTransition( player, EPlayerState.Attack_0 );
				}
				if ( playerAnimationState.FrameIndex == 3 ) {
					GameplayEffectHelper.RunEffect( transform.Position, World );
				}
				break;
			case EPlayerState.Hurt:
				if ( playerAnimationState.NormalizedTime >= 1f ) {
					PushStateTransition( player, EPlayerState.Idle );
				}
				break;
			case EPlayerState.Dying:
				if ( playerAnimationState.NormalizedTime >= 1f ) {
					PushStateTransition( player, EPlayerState.Dead );
				}
				break;
			case EPlayerState.JumpStart:
				playerMovement.Input = moveAxisInput;
				// if ( playerAnimationState.NormalizedTime >= 1f ) {
					PushStateTransition( player, EPlayerState.JumpRaise );
				// }
				break;
			case EPlayerState.JumpRaise: {
				playerMovement.Input = moveAxisInput;
				if ( playerArcadeRigidbody.Velocity.Y >= 0f ) {
					PushStateTransition( player, EPlayerState.JumpTop );
				}

				if ( Has< InputAttackHit >( player ) ) {
					if ( playerSkillCardInventory.HasCard< CardJumpAttackMario >() ) {
						PushStateTransition( player, EPlayerState.AirAttack_0 );
						break;
					}
				}
				
				if ( Has< InputAttackHit >( player ) || moveAxisInput.Y > 0f ) {
					if ( playerSkillCardInventory.HasCard< CardJumpAttackShovelKnight >() ) {
						PushStateTransition( player, EPlayerState.AirAttack_1 );
						break;
					}
				}
				
				var jumpRaiseSign = MathF.Sign( moveAxisInput.X );
				jumpRaiseSign = jumpRaiseSign == 0 ? 1 : jumpRaiseSign;
				SyncPlayerSpriteFace( jumpRaiseSign, ref playerSpriteTransform );
				playerFaceDirection.Value = jumpRaiseSign > 0 ? EActorFaceDirection.E : EActorFaceDirection.W;
				break;
			}
			case EPlayerState.JumpTop:
				// Log.Info( $"[{_game.Frame}] JumpTop tick" );
				if ( playerAnimationState.NormalizedTime >= 1f ) {
					PushStateTransition( player, EPlayerState.JumpDecline );
				}
				break;
			case EPlayerState.JumpDecline: {
				playerMovement.Input = moveAxisInput;
				if ( playerArcadeRigidbodyState.IsCollidingBelow ) {
					PushStateTransition( player, EPlayerState.JumpEnd );
				}
				
				var jumpDeclineSign = MathF.Sign( moveAxisInput.X );
				jumpDeclineSign = jumpDeclineSign == 0 ? 1 : jumpDeclineSign;
				SyncPlayerSpriteFace( jumpDeclineSign, ref playerSpriteTransform );
				playerFaceDirection.Value = jumpDeclineSign > 0 ? EActorFaceDirection.E : EActorFaceDirection.W;
				
				if ( Has< InputAttackHit >( player ) ) {
					if ( playerSkillCardInventory.HasCard< CardJumpAttackMario >() ) {
						PushStateTransition( player, EPlayerState.AirAttack_0 );
						break;
					}
				}
				if ( Has< InputAttackHit >( player ) || moveAxisInput.Y > 0f ) {
					if ( playerSkillCardInventory.HasCard< CardJumpAttackShovelKnight >() ) {
						PushStateTransition( player, EPlayerState.AirAttack_1 );
						break;
					}
				}
				break;
			}
			case EPlayerState.JumpEnd:
				if ( Has< InputJumpHit >( player ) &&
					 playerSkillCardInventory.HasCard< CardJumpLv1 >() ) {
					PushStateTransition( player, EPlayerState.JumpStart );
				}
				if ( !moveAxisInput.IsZero() && playerAnimationState.NormalizedTime > 0.5f ) {
					PushStateTransition( player, EPlayerState.Run );
					break;
				}
				if ( playerAnimationState.NormalizedTime >= 1f ) {
					PushStateTransition( player, EPlayerState.Idle );
				}
				break;
			case EPlayerState.Attack_0: {
				// Log.Info( $"{playerAnimationState.NormalizedTime:0.00} [{playerAnimationState.FrameIndex}]" );
				if ( playerAnimationState.NormalizedTime >= 1f ) {
					PushStateTransition( player, EPlayerState.Idle );
				}
				
				var boxColliderComponent = Get< BoxCollider >( playerDamageEntity.Value );
				var boxCollider = RefValueStorage< Nez.Collider >.GetValue( boxColliderComponent.Id ) as Nez.BoxCollider;
				ref var actorDamagePower = ref Get< ActorDamagePower >( player );
				var actorDamageForce = CalcPlayerPushForce( player, playerSkillCardInventory );
				if ( playerAnimationState.FrameIndex is 2 ) {
					playerDamageCaster.ActiveWithDamageInfo(
						new DamageInfo( damage: actorDamagePower.Value * 1.0f + ( playerLevel.Value - 1 ) * 5f,
							damageForce: new Vector2( playerFaceDirection.Value == EActorFaceDirection.E ? actorDamageForce.X : -actorDamageForce.X, actorDamageForce.Y ) ),
						hitMode: EDamageCasterHitMode.OncePerActivation ); // Single hit per target
					boxCollider.SetSize( 45f, 13f );
					boxCollider.LocalOffset = playerFaceDirection.Value == EActorFaceDirection.E
						? new Vector2( 10f, -12.8f )
						: new Vector2( 4.4f, -12.8f );

					if ( playerSkillCardInventory.HasCard< CardAttackRangeLv1 >() ) {
						boxCollider.SetSize( 63.2f, 13f );
						boxCollider.LocalOffset = playerFaceDirection.Value == EActorFaceDirection.E
							? new Vector2( 22.1f, -12.8f )
							: new Vector2( -7.1f, -12.8f );
					}
					if ( playerSkillCardInventory.HasCard< CardAttackRangeLv2 >() ) {
						boxCollider.SetSize( 120f, 13f );
						boxCollider.LocalOffset = playerFaceDirection.Value == EActorFaceDirection.E
							? new Vector2( 50.5f, -12.8f )
							: new Vector2( -35.5f, -12.8f );
					}
				}
				else {
					playerDamageCaster.Disable();
				}
				
				break;
			}
			case EPlayerState.AirAttack_0: {
				playerArcadeRigidbody.AddImpulse( Vector2.UnitY * 1 * 0.4f, deltaTime );
				
				var boxColliderComponent = Get< BoxCollider >( playerDamageEntity.Value );
				var boxCollider = RefValueStorage< Nez.Collider >.GetValue( boxColliderComponent.Id ) as Nez.BoxCollider;
				ref var actorDamagePower = ref Get< ActorDamagePower >( player );
				var damagePushForce = CalcPlayerPushForce( player, playerSkillCardInventory );
				if ( playerSkillCardInventory.HasCard< CardJumpAttackMarioBoostLv1 >() ) {
					damagePushForce.X *= 2f;
				}
				damagePushForce.Y = -4f;
				playerDamageCaster.ActiveWithDamageInfo(
					new DamageInfo( damage: ( actorDamagePower.Value + ( playerLevel.Value - 1 ) * 5f ) * 2f ,
						damageForce: damagePushForce ),
						hitMode: EDamageCasterHitMode.OncePerActivation,
						hitCooldown: 0.05f ); // Single hit per target
				boxCollider.SetSize( 19f, 13.4f );
				boxCollider.LocalOffset = playerFaceDirection.Value == EActorFaceDirection.E
					? new Vector2( 7f, -10.3f )
					: new Vector2( 7f, -10.3f );
				
				if ( playerSkillCardInventory.HasCard< CardJumpAttackMarioBoostLv2 >() &&
					 playerArcadeRigidbodyState.IsCollidingBelow ) {
					boxCollider.SetSize( 40f, 13.4f );
					boxCollider.LocalOffset = playerFaceDirection.Value == EActorFaceDirection.E
						? new Vector2( 7f, -10.3f )
						: new Vector2( 7f, -10.3f );
				}
				
				if ( playerArcadeRigidbodyState.IsCollidingBelow ) {
					PushStateTransition( player, EPlayerState.JumpEnd );
				}
				break;
			}
			case EPlayerState.AirAttack_1: {
				playerMovement.Input = moveAxisInput;

				if ( playerArcadeRigidbodyState.IsCollidingBelow ) {
					PushStateTransition( player, EPlayerState.Idle );
				}
				
				playerArcadeRigidbody.AddImpulse( Vector2.UnitY * 1 * 0.1f, deltaTime );
				
				var boxColliderComponent = Get< BoxCollider >( playerDamageEntity.Value );
				var boxCollider = RefValueStorage< Nez.Collider >.GetValue( boxColliderComponent.Id ) as Nez.BoxCollider;
				ref var actorDamagePower = ref Get< ActorDamagePower >( player );
				ref var actorDamagePushForce = ref Get< ActorDamagePushForce >( player );
				var damagePushForce = actorDamagePushForce.Value;
				damagePushForce.X = 4f;
				if ( playerSkillCardInventory.HasCard< CardJumpAttackShovelKnightBoostLv1 >() ) {
					damagePushForce.Y = -2f;
				}
				playerDamageCaster.ActiveWithDamageInfo(
					new DamageInfo( damage: actorDamagePower.Value * 0.5f + ( playerLevel.Value - 1 ) * 5f,
						damageForce: damagePushForce ),
						hitMode: EDamageCasterHitMode.OncePerActivation ); // Single hit per target
				boxCollider.SetSize( 19f, 13.4f );
				if ( playerSkillCardInventory.HasCard< CardJumpAttackShovelKnightBoostLv2 >() ) {
					boxCollider.SetSize( 40f, 13.4f );
				}
				boxCollider.LocalOffset = playerFaceDirection.Value == EActorFaceDirection.E
					? new Vector2( 7f, -10.3f )
					: new Vector2( 7f, -10.3f );
				
				if ( playerDamageCasterHitRecord.IsHitAnyTarget() ) {
					playerArcadeRigidbody.Velocity = Vector2.Zero;
					playerArcadeRigidbody.AddImpulse( new Vector2( 0, -3f ), delta.Milliseconds / 1000f );
					PushStateTransition( player, EPlayerState.JumpRaise );
				}
				
				break;
			}
		}
		
		// Damage Handle
		foreach ( var entity in _playerDamageTakenFilter.Entities ) {
			ref var actorHealth = ref Get< ActorHealth >( entity );

			if ( playerState.Value != EPlayerState.Dying &&
				 playerState.Value != EPlayerState.Dead ) {
				if ( actorHealth.Value > 0f ) {
					Set( entity, new PlayerStateTransitionPending( EPlayerState.Hurt ) );
				}
				else {
					Set( entity, new PlayerStateTransitionPending( EPlayerState.Dying ) );
				}
			}
			
			Remove< DamageTaken >( entity );
		}
		
	}

	private void PushStateTransition( Entity player, EPlayerState nextState ) {
		Set( player, new PlayerStateTransitionPending( nextState ) );
	}

	private void SyncPlayerSpriteFace( int sign, ref Transform transform ) {
		transform.Position = sign > 0 ? new Vector2( 80.3f, -71.8f ) : new Vector2( -65.9f, -71.8f );
		transform.Scale = new Vector2( -sign, transform.Scale.Y );
	}

	private Vector2 CalcPlayerPushForce( Entity player, SkillCardInventory skillCardInventory ) {
		Vector2 pushForce = Vector2.Zero;

		if ( Has< ActorDamagePushForce >( player ) ) {
			ref var actorDamagePushForce = ref Get< ActorDamagePushForce >( player );
			pushForce = actorDamagePushForce.Value;
		}

		if ( skillCardInventory.HasCard< CardKnockBackLv1 >() ) {
			pushForce += new Vector2( 8f, 0 );
		}
		if ( skillCardInventory.HasCard< CardKnockBackLv2 >() ) {
			pushForce += new Vector2( 16f, 0 );
		}
		if ( skillCardInventory.HasCard< CardKnockBackLv3 >() ) {
			pushForce *= 2.5f;
		}
		
		if ( skillCardInventory.HasCard< CardKnockUpLv1 >() ) {
			pushForce += new Vector2( 0, -4f );
		}
		if ( skillCardInventory.HasCard< CardKnockUpLv2 >() ) {
			pushForce += new Vector2( 0, -4f );
		}
		
		return pushForce;
	}
	
}
