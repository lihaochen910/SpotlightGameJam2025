using System.Numerics;
using MoonTools.ECS;
using SpotlightGameJam2025.Components;

namespace SpotlightGameJam2025.Components;

/// <summary>
/// Configuration for hit feedback effects (VFX, screen shake, etc.)
/// Attach this to an entity with DamageCaster to specify what happens when hits connect
/// </summary>
public record struct HitFeedbackConfig(
    bool Enabled = true,
    int EffectId = -1,  // Name of the effect sprite animation (-1 = no effect)
    Vector2 EffectOffset = default,  // Offset from hit position
    bool UseScreenShake = false,
    float ScreenShakeIntensity = 5f,
    float ScreenShakeDuration = 0.3f,
    bool ScreenShakeWithRotation = false,
    bool ScreenShakeOncePerFrame = true  // Only shake once even if multiple targets hit
);

/// <summary>
/// Message sent when a damage caster successfully hits a target
/// </summary>
public readonly record struct MessageDamageHit(
    Entity? Source,  // The entity that dealt the damage (e.g., player, enemy)
    Entity DamageCaster,  // The damage caster entity (e.g., weapon hitbox)
    Entity Target,  // The entity that was hit
    Vector2 HitPosition,  // World position where the hit occurred
    DamageInfo DamageInfo  // Damage information
);