// using System.Collections.Immutable;
// using System.Numerics;
// using Foster.Framework;
// using MoonTools.ECS;
// using Nez;
// using Nez.UI;
// using SpotlightGameJam2025.Components;
// using SpotlightGameJam2025.Relations;
// using SpotlightGameJam2025.UI;
// using SpotlightGameJam2025.Utilities;
// using BoxCollider = SpotlightGameJam2025.Components.BoxCollider;
// using Transform = SpotlightGameJam2025.Components.Transform;
//
//
// namespace SpotlightGameJam2025;
//
// public class MoonECSSystem : GameSystemBase {
//
// 	public World World => _world;
// 	
// 	private World _world;
// 	private IImmutableList<EntityComponentReader> _systems;
// 	private IImmutableList<DrawSystem> _drawSystems;
// 	private IImmutableList<EntityComponentReader> _dontPauseSystems;
// 	
// 	public MoonECSSystem(IServiceRegistry registry)
// 		: base(registry)
// 	{
// 		Visible = true;
// 		DrawOrder = 0;
// 	}
//
// 	protected override void LoadContent() {
// 		ReCreateGameWorld();
// 	}
//
// 	public override void Update( GameTime gameTime ) {
// 		if ( Game.IsPaused ) {
// 			foreach ( var system in _dontPauseSystems ) {
// 				if ( system is MoonTools.ECS.System updateableSystem ) {
// 					updateableSystem.Update( gameTime.Elapsed );
// 				}
// 			}
// 		}
// 		else {
// 			foreach ( var system in _systems ) {
// 				if ( system is MoonTools.ECS.System updateableSystem ) {
// 					updateableSystem.Update( gameTime.Elapsed );
// 				}
// 			}
// 		}
// 		
// 		_world.FinishUpdate();
// 	}
//
// 	public override void Draw( GameTime gameTime ) {
// 		foreach ( var drawSystem in _drawSystems ) {
// 			drawSystem.Draw( gameTime.WarpElapsed );
// 		}
// 	}
//
// 	public void ReCreateGameWorld() {
// 		if ( _world != null ) {
//
// 			Visible = false;
// 			
// 			foreach ( var system in _systems ) {
// 				if ( system is IDisposable disposable ) {
// 					disposable.Dispose();
// 				}
// 			}
//
// 			_systems = ImmutableArray< EntityComponentReader >.Empty;
// 			_drawSystems = ImmutableArray< DrawSystem >.Empty;
// 			_dontPauseSystems = ImmutableArray< EntityComponentReader >.Empty;
// 			
// 			_world.Dispose();
// 			_world = null;
// 			
// 			GC.Collect();
// 		}
// 		
// 		_world = new World();
// 		CreateGameWorldSystems( _world );
// 		CreateGameWorldEntities( _world );
// 		
// 		Visible = true;
// 	}
//
// 	private void CreateGameWorldSystems( World world ) {
// 		// Create WidgetSelectCardSystem first and register as service so other systems can access it
// 		var widgetSelectCardSystem = new WidgetSelectCardSystem( world, Services );
// 		Services.AddService( widgetSelectCardSystem );
// 		
// 		_systems = [
// 			// Debug
// 			new DebugEntityHierarchySystem( world, Services ),
// 			new DebugNezUISystem( world, Services ),
// 			
// 			new PlayerInputSystem( world, Services ),
// 			
// 			// Transform
// 			new TransformSystem( world ),
// 			new CameraSystem( world, Services ),
// 			
// 			// Rendering
// 			new BackgroundDrawSystem( world, Game.Batcher ),
// 			new CircleDrawSystem( world, Game.Batcher ),
// 			new SpriteDrawSystem( world, Game.Batcher ),
// 			new DestroyWhenSpriteAnimationFinishSystem( world ),
// 			
// 			// UI
// 			new UICanvasUpdateSystem( world ),
// 			// new UICanvasDrawSystem( world, Game ),
// 			new ActorHealthWidgetSystem( world ),
// 			new PlayerHealthWidgetSystem( world ),
// 			new PlayerExpWidgetSystem( world ),
// 			new PlatformHeightWidgetSystem( world ),
// 			widgetSelectCardSystem, // Card selection UI system
// 			
// 			new UtilityAISystem( world ),
// 			
// 			new ActorMovementSystem( world ),
// 			new FollowCameraSystem( world ),
// 			new CameraShakeSystem( world ),
// 			
// 			// Physics
// 			new PhysicsColliderSystem( world ),
// 			new DebugPhysicsColliderDrawSystem( world, Game.Batcher ),
// 			new DebugCollisionSystem( world ),
// 			new ArcadeRigidbodySystem( world ),
// 			new MoverSystem( world ),
// 			
// 			// Gameplay
// 			new EnemySpawnerSystem( world, Services ),
// 			new ActorLevelExpSystem( world ),
// 			new ActorLevelUpSystem( world, Services ), // Pass services to access WidgetSelectCardSystem
// 			new DropExperienceSystem( world ),
// 			new DropExperienceCollectorSystem( world ),
// 			new GameOverDetectSystem( world ),
// 			
// 			// Platform
// 			new MassSensorSystem( world ),
// 			new PlatformControlSystem( world ),
// 			new MovingPlatformSystem( world ),
// 			new BinaryTorrentSystem( world ),
// 			
// 			new DamageCasterSystem( world ),
// 			new DamageCasterVisualSystem( world, Game.Batcher ),
// 			new HitFeedbackSystem( world ),
// 			new DamageHandleSystem( world ),
// 			
// 			// Player FSM
// 			new PlayerLogicStateSystem( world, Services ),
// 			new Enemy01LogicStateSystem( world ),
// 			new Enemy02LogicStateSystem( world ),
// 			new Enemy03LogicStateSystem( world ),
// 			new Enemy04LogicStateSystem( world ),
// 			new Enemy05LogicStateSystem( world ),
// 			
// 			// Post
// 			new PhysicsColliderPostFrameSystem( world ), // should be tick at LateUpdate
// 			new EnemyInputPostFrameSystem( world ),      // should be tick at LateUpdate
// 			
// 			// Destory System
// 			new EntityPendingDestroySystem( world ),     // should be tick at LateUpdate
// 			
// 		];
//
// 		_drawSystems = [.._systems.Where( sys => sys is DrawSystem ).Select( sys => sys as DrawSystem )];
// 		_dontPauseSystems = [.._systems.Where( sys => sys.GetType().HasAttr< DoNotPauseAttribute >() )];
// 	}
//
// 	private void CreateGameWorldEntities( World world ) {
// 		var camera = world.CreateEntity();
// 		world.Set( camera, new MainCamera() );
// 		world.Set( camera, new Camera() );
// 		world.Set( camera, new CameraViewport( new Point2( Game.Screen.Width, Game.Screen.Height ) ) );
// 		world.Set( camera, new Transform( position: Vector2.Zero, scale: new Vector2( 3.25f, 3.25f ) ) );
// 		world.Set( camera, new TransformMatrix() );
// 		camera.SetName( "MainCamera", world );
//
// 		var cameraFollowPoint = world.CreateEntity();
// 		cameraFollowPoint.SetName( "CameraFollowPoint", world );
// 		world.Set( cameraFollowPoint, new Transform( position: new Vector2( 18f, 18f ) ) );
// 		world.Set( camera, new FollowCamera( Target: cameraFollowPoint, CameraStyle: CameraStyle.LockOn, FollowLerp: 0.1f, FocusOffset: Vector2.Zero ) );
// 		
// 		// UI
// 		CreateUICanvas();
//
// 		var playerEntity = CreatePlayerEntity();
// 		// world.Set( camera, new FollowCamera( Target: playerEntity, CameraStyle: CameraStyle.LockOn, FollowLerp: 0.1f, FocusOffset: new Vector2( 200, 145 ) ) );
// 		
// 		CreatePlatformEntity();
// 		CreateBinaryTorrentEntity();
// 		CreateBackgroundEntity();
// 		
// 		// var circleEntity = world.CreateEntity();
// 		// world.Set( circleEntity, new Transform( Position: Vector2.Zero, 0, Scale: Vector2.One ) );
// 		// world.Set( circleEntity, new CircleShape( Radius: 2f, Step: 8, Color: Color.Green ) );
// 		
// 		// var triggerEntity = world.CreateEntity();
// 		// world.Set( triggerEntity, new Transform( position: new Vector2( 150f, 64f ), 0, scale: Vector2.One ) );
// 		// world.Set( triggerEntity, new TransformMatrix() );
// 		//
// 		// var triggerCollider = new Nez.BoxCollider();
// 		// triggerCollider.Width = 30f;
// 		// triggerCollider.Height = 30f;
// 		// triggerCollider.LocalOffset = new Vector2( 15, -15f );
// 		// triggerCollider.SetupTriggerLayer();
// 		// triggerCollider.IsEnabled = true;
// 		// world.Set( triggerEntity, new BoxCollider( RefValueStorage< Collider >.GetID( triggerCollider ) ) );
//
// 		// CreateDeadZone();
// 		
// 		var wallL = world.CreateEntity();
// 		wallL.SetName( "WallL", World );
// 		world.Set( wallL, new Transform( position: new Vector2( 14.4f, 135f ), 0, scale: Vector2.One ) );
// 		world.Set( wallL, new TransformMatrix() );
// 		var platformLeftCollider = new Nez.BoxCollider();
// 		platformLeftCollider.Width = 26.4f;
// 		platformLeftCollider.Height = 320f;
// 		platformLeftCollider.LocalOffset = new Vector2( 15, -10f );
// 		platformLeftCollider.SetupPlatformLayer();
// 		platformLeftCollider.IsEnabled = true;
// 		world.Set( wallL, new BoxCollider( RefValueStorage< Collider >.GetID( platformLeftCollider ) ) );
// 		
// 		var wallR = world.CreateEntity();
// 		wallR.SetName( "WallR", World );
// 		world.Set( wallR, new Transform( position: new Vector2( 385.7f, 135f ), 0, scale: Vector2.One ) );
// 		world.Set( wallR, new TransformMatrix() );
// 		var platformRightCollider = new Nez.BoxCollider();
// 		platformRightCollider.Width = 26.4f;
// 		platformRightCollider.Height = 320f;
// 		platformRightCollider.LocalOffset = new Vector2( 15, -10f );
// 		platformRightCollider.SetupPlatformLayer();
// 		platformRightCollider.IsEnabled = true;
// 		world.Set( wallR, new BoxCollider( RefValueStorage< Collider >.GetID( platformRightCollider ) ) );
//
// 		var enemySpawner = world.CreateEntity();
// 		World.Set( enemySpawner, new EnemySpawner( SpawnInterval: 3f, MaxEnemyCount: 30 ) );
// 		// World.Set( enemySpawner, new EnemySpawner( SpawnInterval: 3f, MaxEnemyCount: 1 ) );
// 		World.Set( enemySpawner, new EnemySpawnerState( Time: 0f ) );
//
// 		// CreateTrainingBot();
// 	}
//
// 	private Entity CreateUICanvas() {
// 		var canvasEntity = _world.CreateEntity();
// 		canvasEntity.SetName( "UICanvas", _world );
// 		_world.Set( canvasEntity, new Transform() );
// 		var uiStageGameSystem = Services.GetService< UIStageGameSystem >();
// 		var stage = uiStageGameSystem.Stage;
// 		var stageId = RefValueStorage< Stage >.GetID( stage );
// 		_world.Set( canvasEntity, new UICanvas( stageId ) );
// 		var stageRootId = RefValueStorage< Element >.GetID( stage.GetRoot() );
// 		_world.Set( canvasEntity, new UIElement( stageRootId ) );
// 		
// 		var canvasMenu = _world.CreateEntity();
// 		canvasMenu.SetName( "Menu", _world );
// 		_world.Set( canvasMenu, new Transform() );
// 		var menuContainer = uiStageGameSystem.MenuLayer;
// 		var menuContainerId = RefValueStorage< Element >.GetID( menuContainer );
// 		_world.Set( canvasMenu, new UIElement( menuContainerId ) );
// 		_world.Set( canvasMenu, new UILayer( EUILayer.Menu ) );
// 		_world.Relate( canvasEntity, canvasMenu, new TransformParentChildRelation() );
// 		
// 		var canvasWorldUI = _world.CreateEntity();
// 		canvasWorldUI.SetName( "WorldUI", _world );
// 		_world.Set( canvasWorldUI, new Transform() );
// 		var worldUIContainer = uiStageGameSystem.WorldLayer;
// 		var worldUIContainerId = RefValueStorage< Element >.GetID( worldUIContainer );
// 		_world.Set( canvasWorldUI, new UIElement( worldUIContainerId ) );
// 		_world.Set( canvasWorldUI, new UILayer( EUILayer.WorldUI ) );
// 		_world.Relate( canvasEntity, canvasWorldUI, new TransformParentChildRelation() );
// 		
// 		var canvasHUD = _world.CreateEntity();
// 		canvasHUD.SetName( "HUD", _world );
// 		_world.Set( canvasHUD, new Transform() );
// 		var hudContainer = uiStageGameSystem.HUDLayer;
// 		var hudContainerId = RefValueStorage< Element >.GetID( hudContainer );
// 		_world.Set( canvasHUD, new UIElement( hudContainerId ) );
// 		_world.Set( canvasHUD, new UILayer( EUILayer.HUD ) );
// 		_world.Relate( canvasEntity, canvasHUD, new TransformParentChildRelation() );
// 		
// 		var canvasOverlay = _world.CreateEntity();
// 		canvasOverlay.SetName( "Overlay", _world );
// 		_world.Set( canvasOverlay, new Transform() );
// 		var overlayContainer = uiStageGameSystem.OverlayLayer;
// 		var overlayContainerId = RefValueStorage< Element >.GetID( overlayContainer );
// 		_world.Set( canvasOverlay, new UIElement( overlayContainerId ) );
// 		_world.Set( canvasOverlay, new UILayer( EUILayer.Overlay ) );
// 		_world.Relate( canvasEntity, canvasOverlay, new TransformParentChildRelation() );
//
// 		var canvasTopLayer = _world.CreateEntity();
//                          		canvasTopLayer.SetName( "TopLayer", _world );
// 		_world.Set( canvasTopLayer, new Transform() );
// 		var topLayerContainer = uiStageGameSystem.TopLayer;
// 		var topLayerContainerId = RefValueStorage< Element >.GetID( topLayerContainer );
// 		_world.Set( canvasTopLayer, new UIElement( topLayerContainerId ) );
// 		_world.Set( canvasTopLayer, new UILayer( EUILayer.TopLayer ) );
// 		_world.Relate( canvasEntity, canvasTopLayer, new TransformParentChildRelation() );
//
// 		// CreateCardPickUI( canvasOverlay );
//
// 		return canvasEntity;
// 	}
//
// 	private Entity CreateCardPickUI( Entity parent ) {
// 		var uiCardPaneEntity = _world.CreateEntity();
// 		uiCardPaneEntity.SetName( "UICardPane", _world );
// 		World.Set( uiCardPaneEntity, new Transform() );
// 		var parentContainer = World.Get< UIElement >( parent );
// 		var group = RefValueStorage< Element >.GetValue( parentContainer.Id ) as Group;
// 		var widget = new WidgetSelectCard();
// 		widget.FillParent = true;
// 		group.AddElement( widget );
// 		// group.GetStage().SetGamepadFocusElement();
//
// 		widget.SetPosition( new Vector2( 640, 360 ) );
// 		
// 		World.Set( uiCardPaneEntity, new UIElement( RefValueStorage< Element >.GetID( widget ) ) );
// 		_world.Relate( parent, uiCardPaneEntity, new TransformParentChildRelation() );
// 		return uiCardPaneEntity;
// 	}
//
// 	private Entity CreatePlayerEntity() {
// 		var playerEntity = _world.CreateEntity();
// 		playerEntity.SetName( "Player", _world );
// 		_world.Set( playerEntity, new Transform( position: new Vector2( 133f, 40f ), 0, scale: Vector2.One ) );
// 		_world.Set( playerEntity, new TransformMatrix() );
// 		_world.Set( playerEntity, new Player() );
// 		_world.Set( playerEntity, new PlayerInput() );
// 		_world.Set( playerEntity, new PlayerStateController() );
// 		_world.Set( playerEntity, new PlayerStateTransitionPending( EPlayerState.Idle, Force: true ) );
// 		_world.Set( playerEntity, new ActorTeam( EActorTeam.Player ) );
// 		_world.Set( playerEntity, new ActorFaceDirection( EActorFaceDirection.E ) );
// 		_world.Set( playerEntity, new ActorHealth( Value: 100f, MaxValue: 100f ) );
// 		_world.Set( playerEntity, new ActorLevel( 1 ) );
// 		_world.Set( playerEntity, new ActorExperience( Value: 0, Required: 1 ) );
// 		_world.Set( playerEntity, new ArcadeRigidbody( Mass: 1f, Elasticity: 0f, Friction: 0f, Glue: 0, ShouldUseGravity: true ) );
// 		// _world.Set( playerEntity, new Mover( ShouldUseGravity: true ) );
// 		_world.Set( playerEntity, new ActorMovement( Speed: 70f ) );
// 		_world.Set( playerEntity, new Mass( Value: 1f ) );
// 		// _world.Set( playerEntity, new DebugCollisionLogger() );
// 		var playerDamageReceiver = new DamageReceiver();
// 		playerDamageReceiver.Enabled = true;
// 		playerDamageReceiver.SetAsPlayer();
// 		_world.Set( playerEntity, playerDamageReceiver );
// 		_world.Set( playerEntity, new ActorDamagePower( 10f ) );
// 		_world.Set( playerEntity, new ActorDamagePushForce( new Vector2( 4f, 0f ) ) );
// 		_world.Set( playerEntity, new DropExperienceCollector() );
//
// 		var playerSkillCardInventory = new SkillCardInventory();
// 		World.Set( playerEntity, new ActorSkillCardInventory( RefValueStorage< SkillCardInventory >.GetID( playerSkillCardInventory ) ) );
// 		
// 		var playerHealthWidget = new WidgetPlayerHealth();
// 		playerHealthWidget.BarSize = new Vector2( 300f, 15f );
// 		if ( FindUILayer( EUILayer.HUD ) is {} uiHUDContainer ) {
// 			uiHUDContainer.AddElement( playerHealthWidget );
// 			playerHealthWidget.SetPosition( new Vector2( 55f, 55f ) );
// 		}
// 		World.Set( playerEntity, new PlayerHealthWidget( RefValueStorage< Element >.GetID( playerHealthWidget ) ) );
// 		
// 		var playerExpWidget = new WidgetPlayerExp();
// 		playerExpWidget.BarHeight = 3f;
// 		if ( FindUILayer( EUILayer.HUD ) is {} uiContainer ) {
// 			uiContainer.AddElement( playerExpWidget );
// 		}
// 		World.Set( playerEntity, new PlayerExpWidget( RefValueStorage< Element >.GetID( playerExpWidget ) ) );
// 		
// 		var playerBoxCollider = new Nez.BoxCollider();
// 		playerBoxCollider.Width = 14f;
// 		playerBoxCollider.Height = 23f;
// 		playerBoxCollider.LocalOffset = new Vector2( 7, -15f );
// 		playerBoxCollider.SetupActorLayer();
// 		playerBoxCollider.IsEnabled = true;
// 		_world.Set( playerEntity, new BoxCollider( RefValueStorage< Collider >.GetID( playerBoxCollider ) ) );
//
// 		// var e0_Child = _world.CreateEntity();
// 		// _world.Set( e0_Child, new Transform( Position: Vector3.Zero, Quaternion.Identity, Scale: Vector3.One ) );
// 		// _world.Set( e0_Child, new TransformMatrix() );
// 		// _world.Relate( e0_Child, e0, new TransformParentChildRelation() );
//
// 		var playerSpriteEntity = _world.CreateEntity();
// 		playerSpriteEntity.SetName( "Sprite", _world );
// 		_world.Set( playerSpriteEntity, new Transform( position: new Vector2( 80.3f, -68.6f ), 0, scale: Vector2.One ) );
// 		_world.Set( playerSpriteEntity, new TransformMatrix() );
// 		var heroSprite = Assets.GetSprite( "hero" );
// 		var heroSpriteId = RefValueStorage< AseSprite >.GetID( heroSprite );
// 		var heroAnimationId = RefValueStorage< string >.GetID( "idle" );
// 		_world.Set( playerSpriteEntity, new Components.Sprite( heroSpriteId ) );
// 		_world.Set( playerSpriteEntity, new SpriteTintColor( Color.White ) );
// 		_world.Set( playerSpriteEntity, new SpriteAnimationState( heroAnimationId, 0, true ) );
// 		_world.Relate( playerEntity, playerSpriteEntity, new TransformParentChildRelation() ); // make sprite as player child
// 		
// 		var playerDamageEntity = _world.CreateEntity();
// 		playerDamageEntity.SetName( "DamageCaster", _world );
// 		_world.Set( playerDamageEntity, new Transform( position: Vector2.Zero, 0, scale: Vector2.One ) );
// 		_world.Set( playerDamageEntity, new TransformMatrix() );
// 		var playerDamageBoxCollider = new Nez.BoxCollider();
// 		playerDamageBoxCollider.Width = 1f;
// 		playerDamageBoxCollider.Height = 1f;
// 		playerDamageBoxCollider.LocalOffset = Vector2.Zero;
// 		playerDamageBoxCollider.SetupDamageLayer();
// 		playerDamageBoxCollider.IsEnabled = false;
// 		_world.Set( playerDamageEntity, new BoxCollider( RefValueStorage< Collider >.GetID( playerDamageBoxCollider ) ) );
// 		_world.Set( playerDamageEntity, new DamageCasterSource( playerEntity ) );
// 		_world.Set( playerDamageEntity, new DamageCaster( Enabled: false ) );
// 		var hitRecordData = new DamageCasterHitRecordData();
// 		var hitRecordId = RefValueStorage< DamageCasterHitRecordData >.GetID( hitRecordData );
// 		_world.Set( playerDamageEntity, new DamageCasterHitRecord( hitRecordId ) );
// 		_world.Relate( playerEntity, playerDamageEntity, new TransformParentChildRelation() );
//
// 		playerSkillCardInventory.AddCard( new CardJumpLv1() );
// 		// playerSkillCardInventory.AddCard( new CardJumpAttackMario() );
// 		// playerSkillCardInventory.AddCard( new CardJumpAttackMarioBoostLv1() );
// 		// playerSkillCardInventory.AddCard( new CardJumpAttackMarioBoostLv2() );
// 		playerSkillCardInventory.AddCard( new CardJumpAttackShovelKnight() );
// 		playerSkillCardInventory.AddCard( new CardJumpAttackShovelKnightBoostLv1() );
// 		playerSkillCardInventory.AddCard( new CardJumpAttackShovelKnightBoostLv2() );
// 		playerSkillCardInventory.AddCard( new CardAttackRangeLv1() );
// 		playerSkillCardInventory.AddCard( new CardAttackRangeLv2() );
// 		// playerSkillCardInventory.AddCard( new CardFixTPoseGlitch() );
// 		// playerSkillCardInventory.AddCard( new CardFixHealthGlitch() );
// 		
// 		return playerEntity;
// 	}
//
// 	private Entity CreatePlatformEntity() {
// 		var platformEntity = _world.CreateEntity();
// 		platformEntity.SetName( "Platform", World );
// 		_world.Set( platformEntity, new Transform( position: new Vector2( 82.3f, 193.5f ), 0, scale: Vector2.One ) );
// 		_world.Set( platformEntity, new TransformMatrix() );
// 		var platformCollider = new Nez.BoxCollider();
// 		platformCollider.Width = 265.4f;
// 		platformCollider.Height = 19f;
// 		platformCollider.LocalOffset = new Vector2( 132, -5f );
// 		platformCollider.SetupPlatformLayer();
// 		platformCollider.IsEnabled = true;
// 		_world.Set( platformEntity, new BoxCollider( RefValueStorage< Collider >.GetID( platformCollider ) ) );
// 		// _world.Set( platformEntity, new ArcadeRigidbody( Mass: 1000f, Elasticity: 0f, Friction: 0f, Glue: 0, ShouldUseGravity: false ) );
// 		// _world.Set( platformEntity, new ArcadeRigidbody( Mass: 0f, Elasticity: 0f, Friction: 0f, Glue: 0, ShouldUseGravity: false ) );
// 		// _world.Set( platformEntity, new Mover( ShouldUseGravity: false ) );
// 		_world.Set( platformEntity, new Platform( MassThreshold: 10f, MassRatio: 1f, DownwardThreshold: 1.05f ) );
// 		_world.Set( platformEntity, new PlatformController( Speed: 128f ) );
// 		_world.Set( platformEntity, new PlatformSprite( Offset: new Vector2( 0f, -14.5f ) ) );
// 		_world.Set( platformEntity, new PlatformHeight() );
// 		// _world.Set( platformEntity, new MovingPlatform( DetectY: -0.5f ) );
// 		_world.Set( platformEntity, new MassSensor() );
// 		// _world.Set( platformEntity, new DebugCollisionLogger() );
// 		
// 		var platformHeightWidget = new Label( string.Empty );
// 		platformHeightWidget.GetStyle().FontScale = 2f;
// 		// Add these lines to set explicit size
// 		platformHeightWidget.SetWidth( 385f );  // Set appropriate width
// 		platformHeightWidget.SetHeight( 150f ); // Set appropriate height
// 		// platformHeightWidget.SetBackground( new PrimitiveDrawable( Color.Black ) );
// 		if ( FindUILayer( EUILayer.HUD ) is {} uiContainer ) {
// 			uiContainer.AddElement( platformHeightWidget );
// 			platformHeightWidget.SetPosition( 1025f, 3f );
// 		}
// 		World.Set( platformEntity, new PlatformHeightWidget( RefValueStorage< Element >.GetID( platformHeightWidget ) ) );
// 		
// 		return platformEntity;
// 	}
//
// 	private Entity CreateBinaryTorrentEntity() {
// 		var binEntity = _world.CreateEntity();
// 		binEntity.SetName( "BinaryTorrent", World );
// 		_world.Set( binEntity, new Transform( position: new Vector2( 0, 57f ), 0, scale: Vector2.One ) );
// 		_world.Set( binEntity, new TransformMatrix() );
// 		_world.Set( binEntity, new BinaryTorrent( Speed: 128f ) );
// 		
// 		var spriteEntity = _world.CreateEntity();
// 		spriteEntity.SetName( "Sprite", _world );
// 		_world.Set( spriteEntity, new Transform( position: new Vector2( 210f, 243.8f ), 0, scale: Vector2.One * 2f ) );
// 		_world.Set( spriteEntity, new TransformMatrix() );
// 		var sprite = Assets.GetSprite( "binary" );
// 		var spriteId = RefValueStorage< AseSprite >.GetID( sprite );
// 		var animationId = RefValueStorage< string >.GetID( "loop" );
// 		_world.Set( spriteEntity, new Components.Sprite( spriteId ) );
// 		_world.Set( spriteEntity, new SpriteTintColor( Color.White ) );
// 		_world.Set( spriteEntity, new SpriteAnimationState( animationId, 0, true ) );
// 		_world.Relate( binEntity, spriteEntity, new TransformParentChildRelation() ); // make sprite as player child
// 		
// 		var deadzoneEntity = _world.CreateEntity();
// 		deadzoneEntity.SetName( "DeadZone", World );
// 		_world.Set( deadzoneEntity, new Transform( position: new Vector2( 82.3f, 200f ), 0, scale: Vector2.One ) );
// 		_world.Set( deadzoneEntity, new TransformMatrix() );
// 		_world.Set( deadzoneEntity, new DeadZone() );
// 		var platformCollider = new Nez.BoxCollider();
// 		platformCollider.Width = 450f;
// 		platformCollider.Height = 30f;
// 		platformCollider.LocalOffset = new Vector2( 132, -5f );
// 		platformCollider.SetupDamageLayer();
// 		platformCollider.IsEnabled = true;
// 		_world.Set( deadzoneEntity, new BoxCollider( RefValueStorage< Collider >.GetID( platformCollider ) ) );
// 		_world.Set( deadzoneEntity, new ActorTeam( EActorTeam.Neutral ) );
// 		_world.Set( deadzoneEntity, new DamageCaster( Enabled: true, DamageInfo: new DamageInfo( float.MaxValue, Vector2.Zero ) ) );
// 		_world.Set( deadzoneEntity, new DamageCasterSource( deadzoneEntity ) );
// 		_world.Relate( binEntity, deadzoneEntity, new TransformParentChildRelation() );
// 		
// 		return binEntity;
// 	}
//
// 	private Entity CreateBackgroundEntity() {
// 		var bg = _world.CreateEntity();
// 		bg.SetName( "Background", World );
// 		_world.Set( bg, new Transform( position: Vector2.Zero, 0, scale: Vector2.One ) );
// 		_world.Set( bg, new TransformMatrix() );
// 		_world.Set( bg, new Background( Size: new Vector2( 450f, 300f ), Vector2.Zero, SideWallLOffset: new Vector2( 18f, -8f ), SideWallROffset: new Vector2( -430.5f, 0f ) ) );
// 		return bg;
// 	}
//
// 	private Entity CreateDeadZone() {
// 		var deadzoneEntity = _world.CreateEntity();
// 		deadzoneEntity.SetName( "DeadZone", World );
// 		_world.Set( deadzoneEntity, new Transform( position: new Vector2( 82.3f, 258.3f ), 0, scale: Vector2.One ) );
// 		_world.Set( deadzoneEntity, new TransformMatrix() );
// 		_world.Set( deadzoneEntity, new DeadZone() );
// 		var platformCollider = new Nez.BoxCollider();
// 		platformCollider.Width = 450f;
// 		platformCollider.Height = 30f;
// 		platformCollider.LocalOffset = new Vector2( 132, -5f );
// 		platformCollider.SetupDamageLayer();
// 		platformCollider.IsEnabled = true;
// 		_world.Set( deadzoneEntity, new BoxCollider( RefValueStorage< Collider >.GetID( platformCollider ) ) );
// 		_world.Set( deadzoneEntity, new ActorTeam( EActorTeam.Neutral ) );
// 		_world.Set( deadzoneEntity, new DamageCaster( Enabled: true, DamageInfo: new DamageInfo( float.MaxValue, Vector2.Zero ) ) );
// 		_world.Set( deadzoneEntity, new DamageCasterSource( deadzoneEntity ) );
// 		return deadzoneEntity;
// 	}
//
// 	private Entity CreateTrainingBot() {
// 		var enemyEntity = _world.CreateEntity();
// 		enemyEntity.SetName( "training_bot", World );
// 		_world.Set( enemyEntity, new Enemy() );
// 		_world.Set( enemyEntity, new EnemyInput() );
// 		_world.Set( enemyEntity, new ActorTeam( EActorTeam.Enemy ) );
// 		_world.Set( enemyEntity, new Transform( position: new Vector2( 225, 0 ), 0, scale: Vector2.One ) );
// 		_world.Set( enemyEntity, new TransformMatrix() );
// 		_world.Set( enemyEntity, new ActorHealth( Value: 99999f, MaxValue: 99999f ) );
// 		_world.Set( enemyEntity, new ActorFaceDirection( EActorFaceDirection.E ) );
// 		_world.Set( enemyEntity, new ArcadeRigidbody( Mass: 1f, Elasticity: 0f, Friction: 0f, Glue: 0, ShouldUseGravity: true ) );
// 		// Set( enemyEntity, new Mover( ShouldUseGravity: true ) );
// 		_world.Set( enemyEntity, new ActorMovement( Speed: 0f ) );
// 		_world.Set( enemyEntity, new Enemy05StateController() );
// 		_world.Set( enemyEntity, new Mass( Value: 5f ) );
// 		_world.Set( enemyEntity, new DropExperienceWhenDestroy( Value: 2 ) );
// 		
// 		var enemyHealthWidget = new WidgetActorHealth();
// 		if ( FindUILayer( EUILayer.WorldUI ) is {} worldUIContainer ) {
// 			worldUIContainer.AddElement( enemyHealthWidget );
// 		}
// 		_world.Set( enemyEntity, new ActorHealthWidget(
// 			RefValueStorage< Element >.GetID( enemyHealthWidget ),
// 			new Vector2( 0.3f, -32f ) ) );
// 		
// 		var enemyCollider = new Nez.BoxCollider();
// 		enemyCollider.Width = 16.5f;
// 		enemyCollider.Height = 22.5f;
// 		enemyCollider.LocalOffset = new Vector2( 6.5f, -12.3f );
// 		enemyCollider.SetupActorLayer();
// 		enemyCollider.IsEnabled = true;
// 		_world.Set( enemyEntity, new BoxCollider( RefValueStorage< Collider >.GetID( enemyCollider ) ) );
// 		var enemyDamageReceiver = new DamageReceiver();
// 		enemyDamageReceiver.Enabled = true;
// 		enemyDamageReceiver.SetAsEnemy();
// 		_world.Set( enemyEntity, enemyDamageReceiver );
// 		
// 		var enemySpriteEntity = _world.CreateEntity();
// 		enemySpriteEntity.SetName( "Sprite", World );
// 		_world.Set( enemySpriteEntity, new Transform( position: new Vector2( 5.3f, 0.2f ), 0, scale: Vector2.One ) );	
// 		_world.Set( enemySpriteEntity, new TransformMatrix() );
// 		var enemySprite = Assets.GetSprite( "em_05" );
// 		var enemySpriteId = RefValueStorage< AseSprite >.GetID( enemySprite );
// 		var enemyAnimationId = RefValueStorage< string >.GetID( "down" );
// 		_world.Set( enemySpriteEntity, new Components.Sprite( enemySpriteId ) );
// 		_world.Set( enemySpriteEntity, new SpriteTintColor( Color.White ) );
// 		_world.Set( enemySpriteEntity, new SpriteAnimationState( enemyAnimationId, 0, true ) );
// 		_world.Relate( enemyEntity, enemySpriteEntity, new TransformParentChildRelation() ); // make sprite as player child
// 		
// 		return enemyEntity;
// 	}
//
// 	public Group FindUILayer( EUILayer uilayer ) {
// 		// var uiCanvasFilter = world.FilterBuilder.Include< UICanvas >().Build();
// 		// var uiCanvasEntity = uiCanvasFilter.NthEntity( 0 );
// 		// foreach ( var outRelation in world.OutRelations< TransformParentChildRelation >( uiCanvasEntity ) ) {
// 		// 	if ( world.Has< UILayer >( outRelation ) ) {
// 		// 		ref var uiLayer = ref world.Get< UILayer >( outRelation );
// 		// 		if ( uiLayer.Value == uilayer ) {
// 		// 			return outRelation;
// 		// 		}
// 		// 	}
// 		// }
// 		var uiStageGameSystem = Services.GetService< UIStageGameSystem >();
// 		switch ( uilayer ) {
// 			case EUILayer.Menu: return uiStageGameSystem.MenuLayer;
// 			case EUILayer.WorldUI: return uiStageGameSystem.WorldLayer;
// 			case EUILayer.HUD: return uiStageGameSystem.HUDLayer;
// 			case EUILayer.Overlay: return uiStageGameSystem.OverlayLayer;
// 			case EUILayer.TopLayer: return uiStageGameSystem.TopLayer;
// 		}
//
// 		return null;
// 	}
//
// 	// public static Entity? FindPlatform( World world ) {
// 	// 	var uiCanvasFilter = world.FilterBuilder.Include< UICanvas >().Build();
// 	// }
// 	
// }
