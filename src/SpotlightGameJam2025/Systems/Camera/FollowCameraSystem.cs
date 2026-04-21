using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using Nez;
using SpotlightGameJam2025.Components;
using Transform = SpotlightGameJam2025.Components.Transform;


namespace SpotlightGameJam2025;

public class FollowCameraSystem : MoonTools.ECS.System {

	private Filter _cameraFilter;

	public FollowCameraSystem( World world ) : base( world ) {
		_cameraFilter = FilterBuilder
						.Include< FollowCamera >()
						.Include< MainCamera >()
						.Include< Camera >()
						.Include< CameraBounds >()
						.Include< Transform >()
						.Build();
	}

	public override void Update( TimeSpan delta ) {
		foreach ( var entity in _cameraFilter.Entities ) {
			ref var transform = ref Get< Transform >( entity );
			ref var cameraBounds = ref Get< CameraBounds >( entity );
			ref var followCamera = ref Get< FollowCamera >( entity );

			var followCameraState = default( FollowCameraState );
			if ( Has< FollowCameraState >( entity ) ) {
				followCameraState = Get< FollowCameraState >( entity );
			}
			
			// calculate the current deadzone around the camera
			// Camera.Position is the center of the camera view
			var worldSpaceDeadzone = default( RectangleF );
			if (followCamera.DeadzoneMeasurement == FollowCameraMeasurement.FixedPixel) {
				//Calculate in Pixel Units
				worldSpaceDeadzone.X = transform.Position.X + followCamera.Deadzone.X + followCamera.FocusOffset.X;
				worldSpaceDeadzone.Y = transform.Position.Y + followCamera.Deadzone.Y + followCamera.FocusOffset.Y;
				worldSpaceDeadzone.Width = followCamera.Deadzone.Width;
				worldSpaceDeadzone.Height = followCamera.Deadzone.Height;
				followCameraState.WorldSpaceDeadzone = worldSpaceDeadzone;
			}
			else
			{
				//Scale everything according to Camera Bounds
				var screenSize = cameraBounds.Value.Size;
				worldSpaceDeadzone.X = transform.Position.X + (screenSize.X * followCamera.Deadzone.X) + followCamera.FocusOffset.X;
				worldSpaceDeadzone.Y = transform.Position.Y + (screenSize.Y * followCamera.Deadzone.Y) + followCamera.FocusOffset.Y;
				worldSpaceDeadzone.Width = screenSize.X * followCamera.Deadzone.Width;
				worldSpaceDeadzone.Height = screenSize.Y * followCamera.Deadzone.Height;
			}
			followCameraState.WorldSpaceDeadzone = worldSpaceDeadzone;

			// Update Follow
			if ( followCamera.Target != null ) {
				followCameraState.DesiredPositionDelta = Vector2.Zero;

				var desiredPositionDelta = Vector2.Zero;
				if (followCamera.CameraStyle == CameraStyle.LockOn)
				{
					var targetX = 0f;
					var targetY = 0f;

					if ( Has< TransformMatrix >( followCamera.Target.Value ) ) {
						var translation = Get< TransformMatrix >( followCamera.Target.Value ).Value.Translation;
						targetX = translation.X;
						targetY = translation.Y;
					}
					else {
						if ( Has< Transform >( followCamera.Target.Value ) ) {
							var position = Get< Transform >( followCamera.Target.Value ).Position;
							targetX = position.X;
							targetY = position.Y;
						}
					}

					// x-axis
					if (worldSpaceDeadzone.X > targetX || worldSpaceDeadzone.X < targetX)
						desiredPositionDelta.X = targetX - worldSpaceDeadzone.X;

					// y-axis
					if (worldSpaceDeadzone.Y < targetY || worldSpaceDeadzone.Y > targetY)
						desiredPositionDelta.Y = targetY - worldSpaceDeadzone.Y;
				}
				else
				{
					// // make sure we have a targetCollider for CameraWindow. If we dont bail out.
					// if (_targetCollider == null)
					// {
					// 	_targetCollider = _targetEntity.GetComponent<Collider>();
					// 	if (_targetCollider == null)
					// 		return;
					// }
					//
					// var targetBounds = _targetEntity.GetComponent<Collider>().Bounds;
					// if (!_worldSpaceDeadzone.Contains(targetBounds))
					// {
					// 	// x-axis
					// 	if (_worldSpaceDeadzone.Left > targetBounds.Left)
					// 		_desiredPositionDelta.X = targetBounds.Left - _worldSpaceDeadzone.Left;
					// 	else if (_worldSpaceDeadzone.Right < targetBounds.Right)
					// 		_desiredPositionDelta.X = targetBounds.Right - _worldSpaceDeadzone.Right;
					//
					// 	// y-axis
					// 	if (_worldSpaceDeadzone.Bottom < targetBounds.Bottom)
					// 		_desiredPositionDelta.Y = targetBounds.Bottom - _worldSpaceDeadzone.Bottom;
					// 	else if (_worldSpaceDeadzone.Top > targetBounds.Top)
					// 		_desiredPositionDelta.Y = targetBounds.Top - _worldSpaceDeadzone.Top;
					// }
				}

				followCameraState.DesiredPositionDelta = desiredPositionDelta;
			}
			
			// TODO: Set World Position
			transform.Position = Vector2.Lerp(transform.Position, transform.Position + followCameraState.DesiredPositionDelta, followCamera.FollowLerp);
			// transform.Position = transform.Position.Round();

			Set( entity, followCameraState );
		}
		
	}
	
}
