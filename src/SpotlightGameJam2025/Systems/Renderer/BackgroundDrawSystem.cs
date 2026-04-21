using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using SpotlightGameJam2025.Components;
using Transform = SpotlightGameJam2025.Components.Transform;


namespace SpotlightGameJam2025;

public class BackgroundDrawSystem : DrawSystem {

	private readonly Filter _mainCameraFilter;
	private readonly Filter _backgroundFilter;
	private readonly Filter _platformFilter;
	private readonly Batcher _batcher;

	public BackgroundDrawSystem( World world, Batcher batcher ) : base( world ) {
		_mainCameraFilter = FilterBuilder
							.Include< Camera >()
							.Include< MainCamera >()
							.Include< CameraTransformMatrix >()
							.Include< Components.Transform >()
							.Build();

		_backgroundFilter = FilterBuilder
							.Include< Background >()
							.Include< Components.Transform >()
							.Include< TransformMatrix >()
							.Build();
		
		_platformFilter = FilterBuilder
						  .Include< Platform >()
						  .Include< PlatformSprite >()
						  .Include< Components.Transform >()
						  .Include< TransformMatrix >()
						  .Build();

		_batcher = batcher;
	}

	public override void Draw( TimeSpan deltaTime ) {
		if ( _mainCameraFilter.Empty ) {
			return;
		}

		float platformHeight = 0f;
		if ( !_platformFilter.Empty ) {
			var p = _platformFilter.NthEntity( 0 );
			platformHeight = Get< PlatformHeight >( p ).Value;
			platformHeight = platformHeight * 100f * -1f;
		}
		
		var mainCamera = _mainCameraFilter.NthEntity( 0 );
		ref var cameraTransformMatrix = ref Get< CameraTransformMatrix >( mainCamera );
		_batcher.PushMatrix( cameraTransformMatrix.Value );
		
		// Setup background sampler
		var sampler = new TextureSampler(TextureFilter.Nearest, TextureWrap.Repeat);
		_batcher.PushSampler(sampler);

		var bgTexture = Assets.Background;
		var sidewallTexture = Assets.SideWall;
		
		foreach ( var bg in _backgroundFilter.Entities ) {
			ref var transform = ref Get< Transform >( bg );
			ref var background = ref Get< Background >( bg );
			background.ScrollOffset = new Vector2( background.ScrollOffset.X, platformHeight );
			
			Rect area = new Rect( x: transform.Position.X, y: transform.Position.Y, w: background.Size.X, h: background.Size.Y );
			
			// Calculate UV offset based on scroll
			var uvOffsetBGX = background.ScrollOffset.X / bgTexture.Width;
			var uvOffsetBGY = background.ScrollOffset.Y / bgTexture.Height;
			
			var uvOffsetSWX = background.ScrollOffset.X / sidewallTexture.Width;
			var uvOffsetSWY = background.ScrollOffset.Y / sidewallTexture.Height;
		
			// Calculate how many times to repeat the texture
			float tilesBGX = area.Width / bgTexture.Width;
			float tilesBGY = area.Height / bgTexture.Height;
			
			_batcher.Quad(
				bgTexture,
				v0: area.TopLeft,
				v1: area.TopRight,
				v2: area.BottomRight,
				v3: area.BottomLeft,
				t0: new Vector2(uvOffsetBGX, uvOffsetBGY),
				t1: new Vector2(uvOffsetBGX + tilesBGX, uvOffsetBGY),
				t2: new Vector2(uvOffsetBGX + tilesBGX, uvOffsetBGY + tilesBGY),
				t3: new Vector2(uvOffsetBGX, uvOffsetBGY + tilesBGY),
				color: Color.White
			);

			area.Size = new Vector2( sidewallTexture.Width, sidewallTexture.Height * 7f );
			area.Position = new Vector2( area.X + background.SideWallLOffset.X, area.Y + background.SideWallLOffset.Y );
			
			float tilesSWX = area.Width / sidewallTexture.Width;
			float tilesSWY = area.Height / sidewallTexture.Height;
			
			_batcher.Quad(
				sidewallTexture,
				v0: area.TopLeft,
				v1: area.TopRight,
				v2: area.BottomRight,
				v3: area.BottomLeft,
				t0: new Vector2(uvOffsetSWX, uvOffsetSWY),
				t1: new Vector2(uvOffsetSWX + tilesSWX, uvOffsetSWY),
				t2: new Vector2(uvOffsetSWX + tilesSWX, uvOffsetSWY + tilesSWY),
				t3: new Vector2(uvOffsetSWX, uvOffsetSWY + tilesSWY),
				color: Color.White
			);

			_batcher.PushMatrix( Matrix3x2.CreateScale( new Vector2( -1f, 1f ) ) );
			
			area.Position = new Vector2( area.X + background.SideWallROffset.X, area.Y + background.SideWallROffset.Y );
			_batcher.Quad(
				sidewallTexture,
				v0: area.TopLeft,
				v1: area.TopRight,
				v2: area.BottomRight,
				v3: area.BottomLeft,
				t0: new Vector2(uvOffsetSWX, uvOffsetSWY),
				t1: new Vector2(uvOffsetSWX + tilesSWX, uvOffsetSWY),
				t2: new Vector2(uvOffsetSWX + tilesSWX, uvOffsetSWY + tilesSWY),
				t3: new Vector2(uvOffsetSWX, uvOffsetSWY + tilesSWY),
				color: Color.White
			);

			_batcher.PopMatrix();
		}
		
		_batcher.PopSampler();
		
		foreach ( var platform in _platformFilter.Entities ) {
			ref var transformMatrix = ref Get< TransformMatrix >( platform );
			ref var platformSprite = ref Get< PlatformSprite >( platform );
			_batcher.PushMatrix( transformMatrix.Value );
			_batcher.Image( Assets.Platform, platformSprite.Offset, new Vector2(), Vector2.One, 0f, Color.White );
			_batcher.PopMatrix();
		}

		_batcher.PopMatrix();
	}

}