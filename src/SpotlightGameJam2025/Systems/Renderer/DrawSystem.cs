using MoonTools.ECS;


namespace SpotlightGameJam2025;

public class DrawSystem : Renderer {

	public DrawSystem( World world ) : base( world ) {
		
	}

	public virtual void Draw( TimeSpan deltaTime ) {}

}
