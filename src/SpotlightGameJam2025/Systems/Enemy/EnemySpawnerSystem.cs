using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using Nez;
using Nez.UI;
using SpotlightGameJam2025.AI;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Relations;
using SpotlightGameJam2025.UI;
using SpotlightGameJam2025.Utilities;
using BoxCollider = SpotlightGameJam2025.Components.BoxCollider;
using Transform = SpotlightGameJam2025.Components.Transform;


namespace SpotlightGameJam2025;

public sealed class EnemySpawnerSystem : MoonTools.ECS.System {

	private readonly Filter _filter;
	private readonly Filter _enemyFilter;
	private readonly Filter _playerFilter;
	private readonly Filter _platformFilter;
	private GameplayState _gameplayState;

	public EnemySpawnerSystem( World world, IServiceRegistry registry ) : base( world ) {
		_gameplayState = registry.GetService< Game >().GameplayState;
		
		_filter = FilterBuilder
				  .Include< EnemySpawner >()
				  .Build();
		
		_enemyFilter = FilterBuilder
					   .Include< Enemy >()
					   .Exclude< PendingDestroy >()
					   .Build();
		
		_playerFilter = FilterBuilder
						.Include< Player >()
						.Include< ActorLevel >()
						.Exclude< PendingDestroy >()
						.Build();
		
		_platformFilter = FilterBuilder
						  .Include< Platform >()
						  .Build();
	}

	public override void Update( TimeSpan delta ) {
		var deltaTime = delta.Milliseconds / 1000f;

		foreach ( var entity in _filter.Entities ) {
			
			ref var enemySpawner = ref World.Get< EnemySpawner >( entity );
			
			if ( !World.Has< EnemySpawnerState >( entity ) ) {
				World.Set( entity, new EnemySpawnerState( Time: enemySpawner.SpawnInterval ) );
			}
			
			ref var enemySpawnerState = ref World.Get< EnemySpawnerState >( entity );
			enemySpawnerState.Time -= deltaTime;

			if ( enemySpawnerState.Time < 0 ) {
				if ( _enemyFilter.Count < enemySpawner.MaxEnemyCount ) {
					DoSpawnEnemy();
				}
				enemySpawnerState.Time = enemySpawner.SpawnInterval;
			}
			
			enemySpawnerState.EnemyCount = _enemyFilter.Count;

		}
	}

	private void DoSpawnEnemy() {
		if ( _platformFilter.Empty ) {
			return;
		}

		var spawnCount = Rng.Randomized().Int( 1, Mathf.Clamp( GetPlayerLevel() / 2, 1, 10 ) );

		for ( var i = 0; i < spawnCount; i++ ) {
			Rng.Randomized().Choose( new Action[] {
				SpawnEnemy01,
				SpawnEnemy02,
				SpawnEnemy03,
				SpawnEnemy04,
				SpawnEnemy05
			} ).Invoke();
		}
		
		// SpawnEnemy01();
		// SpawnEnemy02();
		// SpawnEnemy03();
		// SpawnEnemy04();
	}

	private void SpawnEnemy01() {
		var platform = _platformFilter.NthEntity( 0 );
		ref var transform = ref Get< Transform >( platform );
		var boxColliderComponent = Get< BoxCollider >( platform );
		var boxCollider = RefValueStorage< Nez.Collider >.GetValue( boxColliderComponent.Id ) as Nez.BoxCollider;
		var spawnPosition = new Vector2(
			Mathf.RandomRange( boxCollider.Bounds.X, boxCollider.Bounds.X + boxCollider.Bounds.Width ),
			transform.Position.Y - 300f );
		
		var enemyEntity = CreateEntity();
		enemyEntity.SetName( "em_01", World );
		Set( enemyEntity, new Enemy() );
		Set( enemyEntity, new EnemyInput() );
		Set( enemyEntity, new ActorTeam( EActorTeam.Enemy ) );
		Set( enemyEntity, new Transform( position: spawnPosition, 0, scale: Vector2.One ) );
		Set( enemyEntity, new TransformMatrix() );
		var enemyHealth = 30f + ( GetPlayerLevel() - 1 ) * 15;
		Set( enemyEntity, new ActorHealth( Value: enemyHealth, MaxValue: enemyHealth ) );
		Set( enemyEntity, new ActorFaceDirection( EActorFaceDirection.E ) );
		Set( enemyEntity, new ArcadeRigidbody( Mass: 1f, Elasticity: 0f, Friction: 0f, Glue: 0, ShouldUseGravity: true ) );
		// Set( enemyEntity, new Mover( ShouldUseGravity: true ) );
		Set( enemyEntity, new ActorMovement( Speed: 20f ) );
		Set( enemyEntity, new Enemy01StateController() );
		Set( enemyEntity, new Mass( Value: 1.5f ) );
		Set( enemyEntity, new DropExperienceWhenDestroy( Value: 1 ) );

		var hasGlitch = false;
		if ( Mathf.RandomBool() ) {
			if ( Rng.Randomized().Chance( 0.75f ) ) {
				Set( enemyEntity, new TPoseGlitch() );
			}
			else {
				if ( Mathf.RandomBool() ) {
					Set( enemyEntity, new HealthGlitch() );
				}
				else {
					Set( enemyEntity, new SpriteGlitch( ApplyInterval: 1.5f, ApplyDuration: 0.75f, Timer: Mathf.RandomRange( 0, 1.5f ) ) );
				}
			}

			hasGlitch = true;
		}
		
		if ( hasGlitch ) {
			var enemyHealthWidget = new WidgetActorHealth();
			if ( _gameplayState.FindUILayer( EUILayer.WorldUI ) is {} worldUIContainer ) {
				worldUIContainer.AddElement( enemyHealthWidget );
			}
			Set( enemyEntity, new ActorHealthWidget(
				RefValueStorage< Element >.GetID( enemyHealthWidget ),
				new Vector2( 0, -24.5f ) ) );
			
			var glitchSpriteEntity = CreateEntity();
			glitchSpriteEntity.SetName( "GlitchSprite", World );
			Set( glitchSpriteEntity, new Transform( position: new Vector2( 6.7f, 6.4f ), 0, scale: new Vector2( 0.8f, 0.8f ) ) );	
			Set( glitchSpriteEntity, new TransformMatrix() );
			var glitchSprite = Assets.GetSprite( "effect" );
			var glitchSpriteId = RefValueStorage< AseSprite >.GetID( glitchSprite );
			var glitchAnimationId = RefValueStorage< string >.GetID( "BUG_effect" );
			Set( glitchSpriteEntity, new Components.Sprite( glitchSpriteId ) );
			Set( glitchSpriteEntity, new SpriteTintColor( Color.White ) );
			Set( glitchSpriteEntity, new SpriteAnimationState( glitchAnimationId, 0, true ) );
			Relate( enemyEntity, glitchSpriteEntity, new TransformParentChildRelation() ); // make sprite as player child
		}
		
		var enemyCollider = new Nez.BoxCollider();
		enemyCollider.Width = 17.4f;
		enemyCollider.Height = 17.7f;
		enemyCollider.LocalOffset = new Vector2( 5, -10f );
		enemyCollider.SetupActorLayer();
		enemyCollider.IsEnabled = true;
		Set( enemyEntity, new BoxCollider( RefValueStorage< Collider >.GetID( enemyCollider ) ) );
		var enemyDamageReceiver = new DamageReceiver();
		enemyDamageReceiver.Enabled = true;
		enemyDamageReceiver.SetAsEnemy();
		Set( enemyEntity, enemyDamageReceiver );
		
		var enemySpriteEntity = CreateEntity();
		Tag( enemySpriteEntity, Game.TAG_Sprite );
		enemySpriteEntity.SetName( "Sprite", World );
		Set( enemySpriteEntity, new Transform( position: new Vector2( 5.3f, -0.5f ), 0, scale: Vector2.One ) );	
		Set( enemySpriteEntity, new TransformMatrix() );
		var enemySprite = Assets.GetSprite( "em_01" );
		var enemySpriteId = RefValueStorage< AseSprite >.GetID( enemySprite );
		var enemyAnimationId = RefValueStorage< string >.GetID( "idle" );
		Set( enemySpriteEntity, new Components.Sprite( enemySpriteId ) );
		Set( enemySpriteEntity, new SpriteTintColor( Color.White ) );
		Set( enemySpriteEntity, new SpriteAnimationState( enemyAnimationId, 0, true ) );
		Relate( enemyEntity, enemySpriteEntity, new TransformParentChildRelation() ); // make sprite as player child

		var enemyAI = EnemyAIFactory.CreateAggressiveMeleeAI();
		var enemyAIId = RefValueStorage< UtilityAI< AIContext > >.GetID( enemyAI );
		Set( enemyEntity, new UtilityAIController( enemyAIId, updatePeriod: 0.2f ) );
		
		var enemyDamageEntity = CreateEntity();
		enemyDamageEntity.SetName( "DamageCaster", World );
		Set( enemyDamageEntity, new Transform( position: Vector2.Zero, 0, scale: Vector2.One ) );
		Set( enemyDamageEntity, new TransformMatrix() );
		var damageBoxCollider = new Nez.BoxCollider();
		damageBoxCollider.Width = 1f;
		damageBoxCollider.Height = 1f;
		damageBoxCollider.LocalOffset = Vector2.Zero;
		damageBoxCollider.SetupDamageLayer();
		damageBoxCollider.IsEnabled = false;
		Set( enemyDamageEntity, new BoxCollider( RefValueStorage< Collider >.GetID( damageBoxCollider ) ) );
		Set( enemyDamageEntity, new DamageCasterSource( enemyEntity ) );
		Set( enemyDamageEntity, new DamageCaster( Enabled: false ) );
		var hitRecordData = new DamageCasterHitRecordData();
		var hitRecordId = RefValueStorage< DamageCasterHitRecordData >.GetID( hitRecordData );
		Set( enemyDamageEntity, new DamageCasterHitRecord( hitRecordId ) );
		Relate( enemyEntity, enemyDamageEntity, new TransformParentChildRelation() );
	}
	
	private void SpawnEnemy02() {
		var platform = _platformFilter.NthEntity( 0 );
		ref var transform = ref World.Get< Transform >( platform );
		var boxColliderComponent = World.Get< BoxCollider >( platform );
		var boxCollider = RefValueStorage< Nez.Collider >.GetValue( boxColliderComponent.Id ) as Nez.BoxCollider;
		var spawnPosition = new Vector2(
			Mathf.RandomRange( boxCollider.Bounds.X, boxCollider.Bounds.X + boxCollider.Bounds.Width ),
			transform.Position.Y - 300f );
		
		var enemyEntity = CreateEntity();
		enemyEntity.SetName( "em_02", World );
		Set( enemyEntity, new Enemy() );
		Set( enemyEntity, new EnemyInput() );
		Set( enemyEntity, new ActorTeam( EActorTeam.Enemy ) );
		Set( enemyEntity, new Transform( position: spawnPosition, 0, scale: Vector2.One ) );
		Set( enemyEntity, new TransformMatrix() );
		var enemyHealth = 30f + ( GetPlayerLevel() - 1 ) * 10;
		Set( enemyEntity, new ActorHealth( Value: enemyHealth, MaxValue: enemyHealth ) );
		Set( enemyEntity, new ActorFaceDirection( EActorFaceDirection.E ) );
		Set( enemyEntity, new ArcadeRigidbody( Mass: 1f, Elasticity: 0f, Friction: 0f, Glue: 0, ShouldUseGravity: true ) );
		// Set( enemyEntity, new Mover( ShouldUseGravity: true ) );
		Set( enemyEntity, new ActorMovement( Speed: 20f ) );
		Set( enemyEntity, new Enemy02StateController() );
		Set( enemyEntity, new Mass( Value: 1.5f ) );
		Set( enemyEntity, new DropExperienceWhenDestroy( Value: 1 ) );
		
		var hasGlitch = false;
		if ( Mathf.RandomBool() ) {
			if ( Mathf.RandomBool() ) {
				Set( enemyEntity, new HealthGlitch() );
			}
			else {
				Set( enemyEntity, new SpriteGlitch( ApplyInterval: 1f, ApplyDuration: 0.5f, Timer: Mathf.RandomRange( 0, 1f ) ) );
			}
			hasGlitch = true;
		}

		if ( hasGlitch ) {
			var enemyHealthWidget = new WidgetActorHealth();
			if ( _gameplayState.FindUILayer( EUILayer.WorldUI ) is {} worldUIContainer ) {
				worldUIContainer.AddElement( enemyHealthWidget );
			}
			Set( enemyEntity, new ActorHealthWidget(
				RefValueStorage< Element >.GetID( enemyHealthWidget ),
				new Vector2( 0, -24.5f ) ) );
			
			var glitchSpriteEntity = CreateEntity();
			glitchSpriteEntity.SetName( "GlitchSprite", World );
			Set( glitchSpriteEntity, new Transform( position: new Vector2( 6.7f, 6.4f ), 0, scale: new Vector2( 0.8f, 0.8f ) ) );	
			Set( glitchSpriteEntity, new TransformMatrix() );
			var glitchSprite = Assets.GetSprite( "effect" );
			var glitchSpriteId = RefValueStorage< AseSprite >.GetID( glitchSprite );
			var glitchAnimationId = RefValueStorage< string >.GetID( "BUG_effect" );
			Set( glitchSpriteEntity, new Components.Sprite( glitchSpriteId ) );
			Set( glitchSpriteEntity, new SpriteTintColor( Color.White ) );
			Set( glitchSpriteEntity, new SpriteAnimationState( glitchAnimationId, 0, true ) );
			Relate( enemyEntity, glitchSpriteEntity, new TransformParentChildRelation() );
		}
		
		var enemyCollider = new Nez.BoxCollider();
		enemyCollider.Width = 17.4f;
		enemyCollider.Height = 17.7f;
		enemyCollider.LocalOffset = new Vector2( 5, -10f );
		enemyCollider.SetupActorLayer();
		enemyCollider.IsEnabled = true;
		Set( enemyEntity, new BoxCollider( RefValueStorage< Collider >.GetID( enemyCollider ) ) );
		var enemyDamageReceiver = new DamageReceiver();
		enemyDamageReceiver.Enabled = true;
		enemyDamageReceiver.SetAsEnemy();
		Set( enemyEntity, enemyDamageReceiver );
		
		var enemySpriteEntity = CreateEntity();
		enemySpriteEntity.SetName( "Sprite", World );
		Tag( enemySpriteEntity, Game.TAG_Sprite );
		Set( enemySpriteEntity, new Transform( position: new Vector2( 5.3f, -0.5f ), 0, scale: Vector2.One ) );	
		Set( enemySpriteEntity, new TransformMatrix() );
		var enemySprite = Assets.GetSprite( "em_02" );
		var enemySpriteId = RefValueStorage< AseSprite >.GetID( enemySprite );
		var enemyAnimationId = RefValueStorage< string >.GetID( "idle" );
		Set( enemySpriteEntity, new Components.Sprite( enemySpriteId ) );
		Set( enemySpriteEntity, new SpriteTintColor( Color.White ) );
		Set( enemySpriteEntity, new SpriteAnimationState( enemyAnimationId, 0, true ) );
		Relate( enemyEntity, enemySpriteEntity, new TransformParentChildRelation() ); // make sprite as player child
		
		var enemyAI = EnemyAIFactory.CreateAggressiveMeleeAI();
		var enemyAIId = RefValueStorage< UtilityAI< AIContext > >.GetID( enemyAI );
		Set( enemyEntity, new UtilityAIController( enemyAIId, updatePeriod: 0.2f ) );
		
		var enemyDamageEntity = CreateEntity();
		enemyDamageEntity.SetName( "DamageCaster", World );
		Set( enemyDamageEntity, new Transform( position: Vector2.Zero, 0, scale: Vector2.One ) );
		Set( enemyDamageEntity, new TransformMatrix() );
		var damageBoxCollider = new Nez.BoxCollider();
		damageBoxCollider.Width = 0f;
		damageBoxCollider.Height = 0f;
		damageBoxCollider.LocalOffset = Vector2.Zero;
		damageBoxCollider.SetupDamageLayer();
		damageBoxCollider.IsEnabled = false;
		Set( enemyDamageEntity, new BoxCollider( RefValueStorage< Collider >.GetID( damageBoxCollider ) ) );
		Set( enemyDamageEntity, new DamageCasterSource( enemyEntity ) );
		Set( enemyDamageEntity, new DamageCaster( Enabled: false ) );
		var hitRecordData = new DamageCasterHitRecordData();
		var hitRecordId = RefValueStorage< DamageCasterHitRecordData >.GetID( hitRecordData );
		Set( enemyDamageEntity, new DamageCasterHitRecord( hitRecordId ) );
		Relate( enemyEntity, enemyDamageEntity, new TransformParentChildRelation() );
	}

	private void SpawnEnemy03() {
		var platform = _platformFilter.NthEntity( 0 );
		ref var transform = ref Get< Transform >( platform );
		var boxColliderComponent = Get< BoxCollider >( platform );
		var boxCollider = RefValueStorage< Nez.Collider >.GetValue( boxColliderComponent.Id ) as Nez.BoxCollider;
		var spawnPosition = new Vector2(
			Mathf.RandomRange( boxCollider.Bounds.X, boxCollider.Bounds.X + boxCollider.Bounds.Width ),
			transform.Position.Y - 300f );
		
		var enemyEntity = CreateEntity();
		enemyEntity.SetName( "em_03", World );
		Set( enemyEntity, new Enemy() );
		Set( enemyEntity, new EnemyInput() );
		Set( enemyEntity, new ActorTeam( EActorTeam.Enemy ) );
		Set( enemyEntity, new Transform( position: spawnPosition, 0, scale: Vector2.One ) );
		Set( enemyEntity, new TransformMatrix() );
		var enemyHealth = 30f + ( GetPlayerLevel() - 1 ) * 5;
		Set( enemyEntity, new ActorHealth( Value: enemyHealth, MaxValue: enemyHealth ) );
		Set( enemyEntity, new ActorFaceDirection( EActorFaceDirection.E ) );
		Set( enemyEntity, new ArcadeRigidbody( Mass: 1f, Elasticity: 0f, Friction: 0f, Glue: 0, ShouldUseGravity: true ) );
		// Set( enemyEntity, new Mover( ShouldUseGravity: true ) );
		Set( enemyEntity, new ActorMovement( Speed: 40f ) );
		Set( enemyEntity, new Enemy03StateController() );
		Set( enemyEntity, new Mass( Value: 1f ) );
		Set( enemyEntity, new DropExperienceWhenDestroy( Value: 1 ) );
		
		var enemyAI = EnemyAIFactory.CreateAggressiveMeleeAI();
		var enemyAIId = RefValueStorage< UtilityAI< AIContext > >.GetID( enemyAI );
		Set( enemyEntity, new UtilityAIController( enemyAIId, updatePeriod: 0.2f ) );
		
		var hasGlitch = false;
		if ( Mathf.RandomBool() ) {
			if ( Mathf.RandomBool() ) {
				Set( enemyEntity, new HealthGlitch() );
			}
			else {
				Set( enemyEntity, new SpriteGlitch( ApplyInterval: 2f, ApplyDuration: 1f, Timer: Mathf.RandomRange( 0, 2f ) ) );
			}
			hasGlitch = true;
		}

		if ( hasGlitch ) {
			var enemyHealthWidget = new WidgetActorHealth();
			if ( _gameplayState.FindUILayer( EUILayer.WorldUI ) is {} worldUIContainer ) {
				worldUIContainer.AddElement( enemyHealthWidget );
			}
			Set( enemyEntity, new ActorHealthWidget(
				RefValueStorage< Element >.GetID( enemyHealthWidget ),
				new Vector2( 0, -24.5f ) ) );
			
			var glitchSpriteEntity = CreateEntity();
			glitchSpriteEntity.SetName( "GlitchSprite", World );
			Set( glitchSpriteEntity, new Transform( position: new Vector2( 6.7f, 6.4f ), 0, scale: new Vector2( 0.8f, 0.8f ) ) );	
			Set( glitchSpriteEntity, new TransformMatrix() );
			var glitchSprite = Assets.GetSprite( "effect" );
			var glitchSpriteId = RefValueStorage< AseSprite >.GetID( glitchSprite );
			var glitchAnimationId = RefValueStorage< string >.GetID( "BUG_effect" );
			Set( glitchSpriteEntity, new Components.Sprite( glitchSpriteId ) );
			Set( glitchSpriteEntity, new SpriteTintColor( Color.White ) );
			Set( glitchSpriteEntity, new SpriteAnimationState( glitchAnimationId, 0, true ) );
			Relate( enemyEntity, glitchSpriteEntity, new TransformParentChildRelation() );
		}
		
		var enemyCollider = new Nez.BoxCollider();
		enemyCollider.Width = 17.4f;
		enemyCollider.Height = 10.5f;
		enemyCollider.LocalOffset = new Vector2( 5, -10f );
		enemyCollider.SetupActorLayer();
		enemyCollider.IsEnabled = true;
		Set( enemyEntity, new BoxCollider( RefValueStorage< Collider >.GetID( enemyCollider ) ) );
		var enemyDamageReceiver = new DamageReceiver();
		enemyDamageReceiver.Enabled = true;
		enemyDamageReceiver.SetAsEnemy();
		Set( enemyEntity, enemyDamageReceiver );
		
		var enemySpriteEntity = CreateEntity();
		enemySpriteEntity.SetName( "Sprite", World );
		Tag( enemySpriteEntity, Game.TAG_Sprite );
		Set( enemySpriteEntity, new Transform( position: new Vector2( 5.3f, -3.7f ), 0, scale: Vector2.One ) );	
		Set( enemySpriteEntity, new TransformMatrix() );
		var enemySprite = Assets.GetSprite( "em_03" );
		var enemySpriteId = RefValueStorage< AseSprite >.GetID( enemySprite );
		var enemyAnimationId = RefValueStorage< string >.GetID( "idle" );
		Set( enemySpriteEntity, new Components.Sprite( enemySpriteId ) );
		Set( enemySpriteEntity, new SpriteTintColor( Color.White ) );
		Set( enemySpriteEntity, new SpriteAnimationState( enemyAnimationId, 0, true ) );
		Relate( enemyEntity, enemySpriteEntity, new TransformParentChildRelation() ); // make sprite as player child
		
		var enemyDamageEntity = CreateEntity();
		enemyDamageEntity.SetName( "DamageCaster", World );
		Set( enemyDamageEntity, new Transform( position: Vector2.Zero, 0, scale: Vector2.One ) );
		Set( enemyDamageEntity, new TransformMatrix() );
		var damageBoxCollider = new Nez.BoxCollider();
		damageBoxCollider.Width = 0f;
		damageBoxCollider.Height = 0f;
		damageBoxCollider.LocalOffset = Vector2.Zero;
		damageBoxCollider.SetupDamageLayer();
		damageBoxCollider.IsEnabled = false;
		Set( enemyDamageEntity, new BoxCollider( RefValueStorage< Collider >.GetID( damageBoxCollider ) ) );
		Set( enemyDamageEntity, new DamageCasterSource( enemyEntity ) );
		Set( enemyDamageEntity, new DamageCaster( Enabled: false ) );
		var hitRecordData = new DamageCasterHitRecordData();
		var hitRecordId = RefValueStorage< DamageCasterHitRecordData >.GetID( hitRecordData );
		Set( enemyDamageEntity, new DamageCasterHitRecord( hitRecordId ) );
		Relate( enemyEntity, enemyDamageEntity, new TransformParentChildRelation() );
	}
	
	private void SpawnEnemy04() {
		var platform = _platformFilter.NthEntity( 0 );
		ref var transform = ref Get< Transform >( platform );
		var boxColliderComponent = Get< BoxCollider >( platform );
		var boxCollider = RefValueStorage< Nez.Collider >.GetValue( boxColliderComponent.Id ) as Nez.BoxCollider;
		var spawnPosition = new Vector2(
			Mathf.RandomRange( boxCollider.Bounds.X, boxCollider.Bounds.X + boxCollider.Bounds.Width ),
			transform.Position.Y - 300f );
		
		var enemyEntity = CreateEntity();
		enemyEntity.SetName( "em_04", World );
		Set( enemyEntity, new Enemy() );
		Set( enemyEntity, new EnemyInput() );
		Set( enemyEntity, new ActorTeam( EActorTeam.Enemy ) );
		Set( enemyEntity, new Transform( position: spawnPosition, 0, scale: Vector2.One ) );
		Set( enemyEntity, new TransformMatrix() );
		var enemyHealth = 30f + ( GetPlayerLevel() - 1 ) * 20;
		Set( enemyEntity, new ActorHealth( Value: enemyHealth, MaxValue: enemyHealth ) );
		Set( enemyEntity, new ActorFaceDirection( EActorFaceDirection.E ) );
		Set( enemyEntity, new ArcadeRigidbody( Mass: 1f, Elasticity: 0f, Friction: 0f, Glue: 0, ShouldUseGravity: true ) );
		// Set( enemyEntity, new Mover( ShouldUseGravity: true ) );
		Set( enemyEntity, new ActorMovement( Speed: 30f ) );
		Set( enemyEntity, new Enemy04StateController() );
		Set( enemyEntity, new Mass( Value: 1f ) );
		Set( enemyEntity, new DropExperienceWhenDestroy( Value: 1 ) );
		
		var enemyAI = EnemyAIFactory.CreateAggressiveMeleeAI();
		var enemyAIId = RefValueStorage< UtilityAI< AIContext > >.GetID( enemyAI );
		Set( enemyEntity, new UtilityAIController( enemyAIId, updatePeriod: 0.2f ) );
		
		var hasGlitch = false;
		if ( Mathf.RandomBool() ) {
			if ( Mathf.RandomBool() ) {
				Set( enemyEntity, new HealthGlitch() );
			}
			else {
				Set( enemyEntity, new SpriteGlitch( ApplyInterval: 2f, ApplyDuration: 1f, Timer: Mathf.RandomRange( 0, 2f ) ) );
			}
			hasGlitch = true;
		}

		if ( hasGlitch ) {
			var enemyHealthWidget = new WidgetActorHealth();
			if ( _gameplayState.FindUILayer( EUILayer.WorldUI ) is {} worldUIContainer ) {
				worldUIContainer.AddElement( enemyHealthWidget );
			}
			Set( enemyEntity, new ActorHealthWidget(
				RefValueStorage< Element >.GetID( enemyHealthWidget ),
				new Vector2( 0.3f, -32f ) ) );
			
			var glitchSpriteEntity = CreateEntity();
			glitchSpriteEntity.SetName( "GlitchSprite", World );
			Set( glitchSpriteEntity, new Transform( position: new Vector2( 6.7f, 6.4f ), 0, scale: new Vector2( 0.8f, 0.8f ) ) );	
			Set( glitchSpriteEntity, new TransformMatrix() );
			var glitchSprite = Assets.GetSprite( "effect" );
			var glitchSpriteId = RefValueStorage< AseSprite >.GetID( glitchSprite );
			var glitchAnimationId = RefValueStorage< string >.GetID( "BUG_effect" );
			Set( glitchSpriteEntity, new Components.Sprite( glitchSpriteId ) );
			Set( glitchSpriteEntity, new SpriteTintColor( Color.White ) );
			Set( glitchSpriteEntity, new SpriteAnimationState( glitchAnimationId, 0, true ) );
			Relate( enemyEntity, glitchSpriteEntity, new TransformParentChildRelation() );
		}
		
		var enemyCollider = new Nez.BoxCollider();
		enemyCollider.Width = 14.5f;
		enemyCollider.Height = 15.9f;
		enemyCollider.LocalOffset = new Vector2( 5, -12.3f );
		enemyCollider.SetupActorLayer();
		enemyCollider.IsEnabled = true;
		Set( enemyEntity, new BoxCollider( RefValueStorage< Collider >.GetID( enemyCollider ) ) );
		var enemyDamageReceiver = new DamageReceiver();
		enemyDamageReceiver.Enabled = true;
		enemyDamageReceiver.SetAsEnemy();
		Set( enemyEntity, enemyDamageReceiver );
		
		var enemySpriteEntity = CreateEntity();
		enemySpriteEntity.SetName( "Sprite", World );
		Tag( enemySpriteEntity, Game.TAG_Sprite );
		Set( enemySpriteEntity, new Transform( position: new Vector2( 5.3f, -2.4f ), 0, scale: Vector2.One ) );	
		Set( enemySpriteEntity, new TransformMatrix() );
		var enemySprite = Assets.GetSprite( "em_04" );
		var enemySpriteId = RefValueStorage< AseSprite >.GetID( enemySprite );
		var enemyAnimationId = RefValueStorage< string >.GetID( "idle" );
		Set( enemySpriteEntity, new Components.Sprite( enemySpriteId ) );
		Set( enemySpriteEntity, new SpriteTintColor( Color.White ) );
		Set( enemySpriteEntity, new SpriteAnimationState( enemyAnimationId, 0, true ) );
		Relate( enemyEntity, enemySpriteEntity, new TransformParentChildRelation() ); // make sprite as player child
		
		var enemyDamageEntity = CreateEntity();
		enemyDamageEntity.SetName( "DamageCaster", World );
		Set( enemyDamageEntity, new Transform( position: Vector2.Zero, 0, scale: Vector2.One ) );
		Set( enemyDamageEntity, new TransformMatrix() );
		var damageBoxCollider = new Nez.BoxCollider();
		damageBoxCollider.Width = 0f;
		damageBoxCollider.Height = 0f;
		damageBoxCollider.LocalOffset = Vector2.Zero;
		damageBoxCollider.SetupDamageLayer();
		damageBoxCollider.IsEnabled = false;
		Set( enemyDamageEntity, new BoxCollider( RefValueStorage< Collider >.GetID( damageBoxCollider ) ) );
		Set( enemyDamageEntity, new DamageCasterSource( enemyEntity ) );
		Set( enemyDamageEntity, new DamageCaster( Enabled: false ) );
		var hitRecordData = new DamageCasterHitRecordData();
		var hitRecordId = RefValueStorage< DamageCasterHitRecordData >.GetID( hitRecordData );
		Set( enemyDamageEntity, new DamageCasterHitRecord( hitRecordId ) );
		Relate( enemyEntity, enemyDamageEntity, new TransformParentChildRelation() );
	}

	private void SpawnEnemy05() {
		var enemyEntity = World.CreateEntity();
		enemyEntity.SetName( "em_05", World );
		Set( enemyEntity, new Enemy() );
		Set( enemyEntity, new EnemyInput() );
		Set( enemyEntity, new ActorTeam( EActorTeam.Enemy ) );
		Set( enemyEntity, new Transform( position: new Vector2( 300, 0 ), 0, scale: Vector2.One ) );
		Set( enemyEntity, new TransformMatrix() );
		var enemyHealth = 50f + ( GetPlayerLevel() - 1 ) * 35f;
		Set( enemyEntity, new ActorHealth( Value: enemyHealth, MaxValue: enemyHealth ) );
		Set( enemyEntity, new ActorFaceDirection( EActorFaceDirection.E ) );
		Set( enemyEntity, new ArcadeRigidbody( Mass: 1f, Elasticity: 0f, Friction: 0f, Glue: 0, ShouldUseGravity: true ) );
		// Set( enemyEntity, new Mover( ShouldUseGravity: true ) );
		Set( enemyEntity, new ActorMovement( Speed: 0f ) );
		Set( enemyEntity, new Enemy05StateController() );
		Set( enemyEntity, new Mass( Value: 5f ) );
		Set( enemyEntity, new DropExperienceWhenDestroy( Value: 2 ) );
		
		var hasGlitch = false;
		if ( Mathf.RandomBool() ) {
			Set( enemyEntity, new SpriteGlitch( ApplyInterval: 2.5f, ApplyDuration: 1f, Timer: Mathf.RandomRange( 0, 2.5f ) ) );
			hasGlitch = true;
		}

		if ( hasGlitch ) {
			var glitchSpriteEntity = CreateEntity();
			glitchSpriteEntity.SetName( "GlitchSprite", World );
			Set( glitchSpriteEntity, new Transform( position: new Vector2( 6.7f, 6.4f ), 0, scale: new Vector2( 0.8f, 0.8f ) ) );	
			Set( glitchSpriteEntity, new TransformMatrix() );
			var glitchSprite = Assets.GetSprite( "effect" );
			var glitchSpriteId = RefValueStorage< AseSprite >.GetID( glitchSprite );
			var glitchAnimationId = RefValueStorage< string >.GetID( "BUG_effect" );
			Set( glitchSpriteEntity, new Components.Sprite( glitchSpriteId ) );
			Set( glitchSpriteEntity, new SpriteTintColor( Color.White ) );
			Set( glitchSpriteEntity, new SpriteAnimationState( glitchAnimationId, 0, true ) );
			Relate( enemyEntity, glitchSpriteEntity, new TransformParentChildRelation() );
		}
		
		var enemyHealthWidget = new WidgetActorHealth();
		if ( _gameplayState.FindUILayer( EUILayer.WorldUI ) is {} worldUIContainer ) {
			worldUIContainer.AddElement( enemyHealthWidget );
		}
		Set( enemyEntity, new ActorHealthWidget(
			RefValueStorage< Element >.GetID( enemyHealthWidget ),
			new Vector2( 0, -24.5f ) ) );
		
		var enemyCollider = new Nez.BoxCollider();
		enemyCollider.Width = 16.5f;
		enemyCollider.Height = 22.5f;
		enemyCollider.LocalOffset = new Vector2( 6.5f, -12.3f );
		enemyCollider.SetupActorLayer();
		enemyCollider.IsEnabled = true;
		Set( enemyEntity, new BoxCollider( RefValueStorage< Collider >.GetID( enemyCollider ) ) );
		var enemyDamageReceiver = new DamageReceiver();
		enemyDamageReceiver.Enabled = true;
		enemyDamageReceiver.SetAsEnemy();
		Set( enemyEntity, enemyDamageReceiver );
		
		var enemySpriteEntity = CreateEntity();
		enemySpriteEntity.SetName( "Sprite", World );
		Tag( enemySpriteEntity, Game.TAG_Sprite );
		Set( enemySpriteEntity, new Transform( position: new Vector2( 5.3f, 0.2f ), 0, scale: Vector2.One ) );	
		Set( enemySpriteEntity, new TransformMatrix() );
		var enemySprite = Assets.GetSprite( "em_05" );
		var enemySpriteId = RefValueStorage< AseSprite >.GetID( enemySprite );
		var enemyAnimationId = RefValueStorage< string >.GetID( "down" );
		Set( enemySpriteEntity, new Components.Sprite( enemySpriteId ) );
		Set( enemySpriteEntity, new SpriteTintColor( Color.White ) );
		Set( enemySpriteEntity, new SpriteAnimationState( enemyAnimationId, 0, true ) );
		Relate( enemyEntity, enemySpriteEntity, new TransformParentChildRelation() ); // make sprite as player child
	}

	private int GetPlayerLevel() {
		var level = 1;

		if ( !_playerFilter.Empty ) {
			var player = _playerFilter.NthEntity( 0 );
			level = Get< ActorLevel >( player ).Value;
		}
		
		return level;
	}
	
}