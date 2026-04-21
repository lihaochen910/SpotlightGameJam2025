using System.Numerics;
using Foster.Framework;
using ImGuiNET;
using MoonTools.ECS;


namespace SpotlightGameJam2025;

public class ImGuiGameSystem : GameSystemBase {

	public event Action OnImGuiLayout;

	public ImGuiRenderer ImGuiRenderer => _imImGuiRenderer;
	
	private readonly ImGuiRenderer _imImGuiRenderer;
	private App _app;
	private Image _image;
	private Texture _texture;

	public ImGuiGameSystem( IServiceRegistry registry ) : base( registry ) {
		Visible = true;
		DrawOrder = 2;
		
		_app = registry.GetService< App >();
		_imImGuiRenderer = new ImGuiRenderer( _app );
	}

	protected override void LoadContent() {
		_image = new Image( 1, 1 );
		_image.SetPixel( 0, Color.Aqua );
		_texture = new Texture( GraphicsDevice, _image );
	}

	public override void Update( GameTime gameTime ) {
		_imImGuiRenderer.BeginLayout();
		
		// toggle text input if ImGui wants it
		if (_imImGuiRenderer.WantsTextInput)
			_app.Window.StartTextInput();
		else
			_app.Window.StopTextInput();

		// ImGui.SetNextWindowSize(new Vector2(400, 300), ImGuiCond.Appearing);
		// if (ImGui.Begin("Hello Foster x Dear ImGui"))
		// {
		// 	// show an Image button
		// 	var imageId = _imImGuiRenderer.GetTextureID( _texture );
		// 	if (ImGui.ImageButton("Image", imageId, new Vector2(32, 32)))
		// 		ImGui.OpenPopup("Image Button");
		//
		// 	// image buttton popup
		// 	if (ImGui.BeginPopup("Image Button"))
		// 	{
		// 		ImGui.Text("You pressed the Image Button!");
		// 		ImGui.EndPopup();
		// 	}
		//
		// 	// custom sprite batcher inside imgui window
		// 	ImGui.Text("Some Foster Sprite Batching:");
		// 	var size = new Vector2(ImGui.GetContentRegionAvail().X, 200);
		// 	if (_imImGuiRenderer.BeginBatch(size, out var batch, out var bounds))
		// 	{
		// 		batch.CheckeredPattern(bounds, 16, 16, Color.DarkGray, Color.Gray);
		// 		batch.Circle(bounds.Center, 32, 16, Color.Red);
		// 	}
		// 	_imImGuiRenderer.EndBatch();
		//
		// 	ImGui.Text("That was pretty cool!");	
		// }
		// ImGui.End();
		//
		// ImGui.ShowDemoWindow();
		
		OnImGuiLayout?.Invoke();
		
		_imImGuiRenderer.EndLayout();
	}

	public override void Draw( GameTime gameTime ) {
		_imImGuiRenderer.Render();
	}
	
}
