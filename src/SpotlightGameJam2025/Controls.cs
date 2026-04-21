using Foster.Framework;


namespace SpotlightGameJam2025;

public class Controls(Foster.Framework.Input input) {
	
	public readonly VirtualStick Move = new(input, "Move", 
		new StickBindingSet()
			.AddArrowKeys()
			.AddLeftJoystick(deadzone: 0.1f)
			.AddDPad()
			.AddWasd()
			.Add(Axes.LeftX, 0.25f, Axes.LeftY, 0.50f, 0.25f)
	);
	
	public readonly VirtualAction Attack = new(input, "Attack",
		new ActionBindingSet()
			.Add(Keys.J)
			.Add(Buttons.West)
	);

	public readonly VirtualAction Jump = new(input, "Jump",
		new ActionBindingSet()
			.Add(Keys.K)
			.Add(Keys.Space)
			.Add(Buttons.South)
	);
	
}
