using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using SpotlightGameJam2025.Components;
using SpotlightGameJam2025.Utilities;


namespace SpotlightGameJam2025;

/// <summary>
/// System that handles visual and audio feedback when damage hits connect.
/// This system listens for MessageDamageHit messages and spawns effects, screen shakes, etc.
/// </summary>
public class HitFeedbackSystem : MoonTools.ECS.System {

    public HitFeedbackSystem(World world) : base(world) {}

    public override void Update(TimeSpan delta) {
        // Track if we've already shaken the screen this frame for "once per frame" configs
        var hasShakeTriggeredThisFrame = false;

        foreach ( var message in ReadMessages< MessageDamageHit >() ) {
            // Check if the damage caster has a hit feedback config
            if ( !Has< HitFeedbackConfig >( message.DamageCaster ) ) {
                continue;
            }

            var config = Get< HitFeedbackConfig >( message.DamageCaster );

            if ( !config.Enabled ) {
                continue;
            }

            // Spawn visual effect at hit position
            if ( config.EffectId != -1 ) {
                SpawnHitEffect( config.EffectId.GetRef< string >(), message.HitPosition + config.EffectOffset );
            }

            // Trigger screen shake
            if ( config.UseScreenShake ) {
                // Check if we should only shake once per frame
                if ( config.ScreenShakeOncePerFrame ) {
                    if ( !hasShakeTriggeredThisFrame ) {
                        TriggerScreenShake( config );
                        hasShakeTriggeredThisFrame = true;
                    }
                }
                else {
                    // Shake for every hit
                    TriggerScreenShake( config );
                }
            }
        }
    }

    /// <summary>
    /// Spawn a visual effect at the hit location
    /// </summary>
    private void SpawnHitEffect( string effectName, Vector2 position ) {
        var entity = CreateEntity();
        entity.SetName( $"HitEffect_{effectName}", World );

        Set( entity, new Components.Transform( position: position, 0, scale: Vector2.One ) );
        Set( entity, new TransformMatrix() );

        // Load the effect sprite
        var effectSprite = Assets.GetSprite( "effect" );

        if ( effectSprite == null ) {
            Log.Warning( $"HitFeedbackSystem: Effect sprite '{effectName}' not found!" );
            Destroy( entity );
            return;
        }

        var effectSpriteId = RefValueStorage< AseSprite >.GetID( effectSprite );
        Set( entity, new Components.Sprite( effectSpriteId ) );
        Set( entity, new SpriteTintColor( Color.White ) );

        // Get the default animation name from the sprite
        // Assuming the effect has an animation, you can configure this
        var animationId = RefValueStorage< string >.GetID( effectName );
        Set( entity, new SpriteAnimationState( animationId, 0, Loop: false ) );
        Set( entity, new DestroyWhenSpriteAnimationFinish() );
    }

    /// <summary>
    /// Trigger a screen shake effect
    /// </summary>
    private void TriggerScreenShake(HitFeedbackConfig config) {
        CameraShakeHelper.TriggerCustom(
            World,
            intensity: config.ScreenShakeIntensity,
            duration: config.ScreenShakeDuration,
            withRotation: config.ScreenShakeWithRotation
        );
    }
}