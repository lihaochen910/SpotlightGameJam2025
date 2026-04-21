using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Utilities;
using Transform = SpotlightGameJam2025.Components.Transform;


namespace SpotlightGameJam2025;

public class SpriteDrawSystem : DrawSystem {

	private Filter _mainCameraFilter;
	private Filter _spriteFilter;
	private Batcher _batcher;

	public SpriteDrawSystem( World world, Batcher batcher ) : base( world ) {
		_mainCameraFilter = FilterBuilder
							.Include< Camera >()
							.Include< MainCamera >()
							.Include< CameraTransformMatrix >()
							.Build();

		_spriteFilter = FilterBuilder
						.Include< Components.Sprite >()
						.Include< TransformMatrix >()
						.Build();

		_batcher = batcher;
	}

	public override void Draw( TimeSpan deltaTime ) {
		if ( _mainCameraFilter.Empty ) {
			return;
		}
		
		if ( _spriteFilter.Empty ) {
			return;
		}

		var mainCamera = _mainCameraFilter.NthEntity( 0 );
		ref var cameraTransform = ref Get< Transform >( mainCamera );
		ref var cameraTransformMatrix = ref Get< CameraTransformMatrix >( mainCamera );
		// _batcher.PushMatrix( 
		//  -new Vector2( cameraTransform.Position.X, cameraTransform.Position.Y ),
		//  new Vector2( cameraTransform.Scale.X, cameraTransform.Scale.Y ),
		//  0f );
		_batcher.PushMatrix( cameraTransformMatrix.Value );

		var delta = deltaTime.Milliseconds / 1000f;
		foreach ( var spriteEntity in _spriteFilter.Entities ) {
			var transform = Get< Transform >( spriteEntity );
			var transformMatrix = Get< TransformMatrix >( spriteEntity );
			var spriteComponent = Get< Components.Sprite >( spriteEntity );
			ref var spriteAnimationState = ref Get< SpriteAnimationState >( spriteEntity );
			var sprite = RefValueStorage< AseSprite >.GetValue( spriteComponent.SpriteId );
			var tintColor = Color.White;
			if ( Has< SpriteTintColor >( spriteEntity ) ) {
				tintColor = Get< SpriteTintColor >( spriteEntity ).Value;
			}

			Material? spriteMaterial = null;
			if ( Has< SpriteMaterial >( spriteEntity ) ) {
				ref var spriteMaterialComponent = ref Get< SpriteMaterial >( spriteEntity );
				if ( spriteMaterialComponent.Id != null ) {
					spriteMaterial = spriteMaterialComponent.Id.Value.GetRef< Material >();
				}
			}

			var euler = transform.Rotation;

			spriteAnimationState.AnimationTime += spriteAnimationState.AnimationSpeed * delta;
			spriteAnimationState.Time += spriteAnimationState.AnimationSpeed * delta;
			
			var animationName = RefValueStorage< string >.GetValue( spriteAnimationState.AnimationNameId );
			var animationVal = sprite.GetAnimation( animationName );
			if ( animationVal == null ) {
				Log.Error( $"[SpriteDrawSystem] animation: {animationName} not found." );
				spriteAnimationState.AnimationTime = 0f;
				spriteAnimationState.NormalizedTime = 1f;
				spriteAnimationState.FrameIndex = -1;
			}
			else {
				var animation = animationVal!.Value;
				if ( spriteAnimationState.Loop && spriteAnimationState.AnimationTime > animation.Duration ) {
					spriteAnimationState.AnimationTime = 0f;
				}
				spriteAnimationState.NormalizedTime = spriteAnimationState.AnimationTime / animation.Duration;
			
				var frame = sprite.GetFrameAt( animation, spriteAnimationState.AnimationTime, spriteAnimationState.Loop );
				spriteAnimationState.FrameIndex = frame.Index - animation.FrameStart;
				
				_batcher.PushMatrix( transformMatrix.Value );
				
					if ( spriteMaterial != null ) {
						_batcher.PushMaterial( spriteMaterial );
					}
				
					// _batcher.PushMatrix( Matrix3x2.CreateScale( transform.Scale.X, transform.Scale.Y ) );
					_batcher.Image( frame.Subtexture, Vector2.Zero, sprite.Origin, Vector2.One, euler, tintColor );
					
					// _batcher.DrawCoordinateSystem( Vector2.Zero, arrowLength: 10f, arrowHeadSize: 5f );
					// _batcher.DrawCoordinateSystem( sprite.Origin, arrowLength: 10f, arrowHeadSize: 5f );
					
					// _batcher.PushSampler( new TextureSampler( TextureFilter.Linear, TextureWrap.Clamp ) );
					// _batcher.Text( Assets.Font, $"sprite", Vector2.Zero, Color.White );
					// _batcher.PopSampler();
					
					// _batcher.PopMatrix();
					
					if ( spriteMaterial != null ) {
						_batcher.PopMaterial();
					}
					
				_batcher.PopMatrix();
			}
		}

		_batcher.PopMatrix();

	}
	
}


public sealed class DestroyWhenSpriteAnimationFinishSystem : MoonTools.ECS.System {

	private readonly Filter _filter;

	public DestroyWhenSpriteAnimationFinishSystem( World world ) : base( world ) {
		_filter = FilterBuilder
				  .Include< SpriteAnimationState >()
				  .Include< DestroyWhenSpriteAnimationFinish >()
				  .Exclude< PendingDestroy >()
				  .Build();
	}

	public override void Update( TimeSpan delta ) {
		foreach ( var entity in _filter.Entities ) {
			ref var spriteAnimationState = ref Get< SpriteAnimationState >( entity );
			if ( spriteAnimationState.NormalizedTime >= 1f ) {
				World.PendingDestroy( entity );
			}
		}
	}
	
}
