namespace Foster.Framework;

/// <summary>
/// Manages the <see cref="GraphicsDevice"/> lifecycle.
/// </summary>
public class GraphicsDeviceManager : ComponentBase, IGraphicsDeviceService {

	public GraphicsDevice GraphicsDevice { get; }
	
	public GraphicsDeviceManager(GraphicsDevice graphicsDevice)
	{
		GraphicsDevice = graphicsDevice;
	}
	
}
