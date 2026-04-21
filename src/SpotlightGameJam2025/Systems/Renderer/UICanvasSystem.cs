using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using Nez.UI;
using SpotlightGameJam2025.Components;


namespace SpotlightGameJam2025;

[DoNotPause]
public sealed class UICanvasUpdateSystem : MoonTools.ECS.System, IDisposable {

	private readonly Filter _cameraFilter;
	private readonly Filter _canvasFilter;
	private readonly Filter _elementFilter;

	public UICanvasUpdateSystem( World world ) : base( world ) {

		_cameraFilter = FilterBuilder.Include< Camera >()
									 .Include< MainCamera >()
									 .Include< CameraTransformMatrix >()
									 .Build();

		_canvasFilter = FilterBuilder
						.Include< UICanvas >()
						.Build();
		
		_elementFilter = FilterBuilder
						 .Include< UIElement >()
						 .Build();
	}
	
	public void Dispose() {
		foreach ( var entity in _canvasFilter.Entities ) {
			var uiCanvasComponent = Get< UICanvas >( entity );
			var stage = RefValueStorage< Stage >.GetValue( uiCanvasComponent.StageId );
			stage.FunctionWorldToScreenPoint = null;
			stage.FunctionScreenToWorldPoint = null;
		}
	}

	public override void Update( TimeSpan delta ) {
		if ( _cameraFilter.Empty ) {
			return;
		}
		
		foreach ( var entity in _canvasFilter.Entities ) {
			var uiCanvasComponent = Get< UICanvas >( entity );
			var stage = RefValueStorage< Stage >.GetValue( uiCanvasComponent.StageId );
			stage.FunctionWorldToScreenPoint = WorldToScreenPoint;
			stage.FunctionScreenToWorldPoint = ScreenToWorldPoint;
		}
		
		// foreach ( var entity in _elementFilter.Entities ) {
		// 	var uiElementComponent = Get< UIElement >( entity );
		// 	var element = RefValueStorage< Element >.GetValue( uiElementComponent.Id );
		// 	element.SetVisible( uiElementComponent.Visible );
		// }
	}

	private Vector2 WorldToScreenPoint( Vector2 worldPosition ) {
		if (_cameraFilter.Empty)
			return worldPosition;
		
		var mainCameraEntity = _cameraFilter.NthEntity( 0 );

		var cameraTransformMatrix = World.Get< CameraTransformMatrix >( mainCameraEntity ).Value;
		return CameraSystem.WorldToScreenPoint( worldPosition, ref cameraTransformMatrix );
	}
	
	private Vector2 ScreenToWorldPoint( Vector2 screenCoords ) {
		if (_cameraFilter.Empty)
			return screenCoords;
		
		var mainCameraEntity = _cameraFilter.NthEntity( 0 );

		var cameraInverseTransformMatrix = World.Get< CameraInverseTransformMatrix >( mainCameraEntity ).Value;
		return CameraSystem.ScreenToWorldPoint( screenCoords, ref cameraInverseTransformMatrix );
	}

	
}


public sealed class UICanvasDrawSystem : DrawSystem {

	private readonly Filter _cameraFilter;
	private readonly Filter _canvasFilter;
	private readonly Game _game;

	public UICanvasDrawSystem( World world, Game game ) : base( world ) {
		
		_cameraFilter = FilterBuilder.Include< Camera >()
									 .Include< MainCamera >()
									 .Include< CameraTransformMatrix >()
									 .Build();
		
		_canvasFilter = FilterBuilder
						.Include< UICanvas >()
						.Build();

		_game = game;
	}
	
	public override void Draw( TimeSpan deltaTime ) {
		if ( _cameraFilter.Empty ) {
			return;
		}

		var mainCameraEntity = _cameraFilter.NthEntity( 0 );
		
		foreach ( var entity in _canvasFilter.Entities ) {
			var uiCanvasComponent = Get< UICanvas >( entity );
			var stage = RefValueStorage< Stage >.GetValue( uiCanvasComponent.StageId );
			stage.Render( _game.Batcher );
			
			// Debug
			// _game.Batcher.Text( Assets.PixelFont, $"Mouse: {stage.GetMousePosition()}", new Vector2( 0, 0 ), Color.White );
			// _game.Batcher.Text( Assets.PixelFont, $"MouseInStage: {stage.ScreenToStageCoordinates( stage.GetMousePosition() )}", new Vector2( 0, 12f ), Color.White );
			// _game.Batcher.Text( Assets.PixelFont, $"Input::Mouse: {Input.MousePosition}", new Vector2( 0, 24f ), Color.White );
			// _game.Batcher.Text( Assets.PixelFont, $"Game::Mouse: {_game.Input.Mouse.Position}", new Vector2( 0, 36f ), Color.White );

			// var inputPos = stage.ScreenToStageCoordinates( stage.GetMousePosition() );
			// Element hit = stage.Hit( inputPos );
			// _game.Batcher.Text( Assets.PixelFont, $"Hit: {hit} ${hit?.GetHashCode()}", new Vector2( 0, 36f ), Color.White );
		}
	}

}
