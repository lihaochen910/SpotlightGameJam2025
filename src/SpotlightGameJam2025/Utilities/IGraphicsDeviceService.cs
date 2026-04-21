namespace Foster.Framework;

/// <summary>
/// Service providing method to access GraphicsDevice life-cycle.
/// </summary>
public interface IGraphicsDeviceService
{
	// /// <summary>
	// /// Occurs when a device is created.
	// /// </summary>
	// event EventHandler<EventArgs> DeviceCreated;
	//
	// /// <summary>
	// /// Occurs when a device is disposing.
	// /// </summary>
	// event EventHandler<EventArgs> DeviceDisposing;
	//
	// /// <summary>
	// /// Occurs when a device is reseted.
	// /// </summary>
	// event EventHandler<EventArgs> DeviceReset;
	//
	// /// <summary>
	// /// Occurs when a device is resetting.
	// /// </summary>
	// event EventHandler<EventArgs> DeviceResetting;

	/// <summary>
	/// Gets the current graphcs device.
	/// </summary>
	/// <value>The graphics device.</value>
	GraphicsDevice GraphicsDevice { get; }
}
