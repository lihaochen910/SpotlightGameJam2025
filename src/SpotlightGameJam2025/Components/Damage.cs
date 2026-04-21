using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using Nez;


namespace SpotlightGameJam2025.Components;

[Flags]
public enum EDamageFilter {
	None = 1 << 0,
	Player = 1 << 1,
	Enemy = 1 << 2,
	Environment = 1 << 3
}


public record struct DamageReceiver( bool Enabled = true, EDamageFilter Filter = EDamageFilter.None ) {

	public bool CanReceive( EActorTeam fromActorTeam ) {
		if ( !Enabled ) {
			return false;
		}

		switch ( fromActorTeam ) {
			case EActorTeam.Player: return Filter.HasFlag( EDamageFilter.Player );
			case EActorTeam.Enemy:  return Filter.HasFlag( EDamageFilter.Enemy );
			case EActorTeam.Neutral:  return Filter.HasFlag( EDamageFilter.Environment );
		}

		return false;
	}

	public void SetAsPlayer() {
		Filter = Filter.With( EDamageFilter.Enemy | EDamageFilter.Environment );
	}
	
	public void SetAsEnemy() {
		Filter = Filter.With( EDamageFilter.Player | EDamageFilter.Environment );
	}
	
}


public record struct DamageCaster(
	bool Enabled = false,
	DamageInfo? DamageInfo = null,
	EDamageCasterHitMode HitMode = EDamageCasterHitMode.OncePerActivation,
    float HitCooldown = 0.5f ) {

	public void ActiveWithDamageInfo( in DamageInfo damageInfo, EDamageCasterHitMode hitMode = EDamageCasterHitMode.OncePerActivation, 
        float hitCooldown = 0.5f ) {
		Enabled = true;
		DamageInfo = damageInfo;
		HitMode = hitMode;
        HitCooldown = hitCooldown;
	}

	public void Disable() {
		Enabled = false;
		DamageInfo = null;
	}

	public void DisableAndClean( Entity entity, World world ) {
		Enabled = false;
		DamageInfo = null;

		// Clear hit records when attack ends
		if ( world.Has< DamageCasterHitRecord >( entity ) ) {
			ref var hitRecord = ref world.Get< DamageCasterHitRecord >( entity );
			var hitRecordData = hitRecord.GetData();
			hitRecordData.Clear();
		}
	}
	
}
public record struct DamageCasterSource( Entity? Source );

public record struct DamageCasterVisual( Color Color );

// Damage filter mode enum
public enum EDamageCasterHitMode {
    /// <summary>
    /// Single hit per target per activation (default for most melee attacks)
    /// </summary>
    OncePerActivation,
    
    /// <summary>
    /// Continuous damage with cooldown per target (for DoT effects, 持续伤害区域)
    /// </summary>
    ContinuousWithCooldown
}

// Hit record data class - stores the actual hit tracking data
public class DamageCasterHitRecordData {
    public HashSet<Entity> HitTargets { get; set; }
    public Dictionary<Entity, float> TargetCooldowns { get; set; } // Entity -> time remaining until can hit again
    
    public DamageCasterHitRecordData() {
        HitTargets = new HashSet<Entity>();
        TargetCooldowns = new Dictionary<Entity, float>();
    }

	public bool HasHitAnyTarget() => HitTargets.Count > 0;
    
    /// <summary>
    /// Check if target can be damaged
    /// </summary>
    public bool CanDamageTarget(Entity target, EDamageCasterHitMode mode, float cooldownDuration) {
        switch (mode) {
            case EDamageCasterHitMode.OncePerActivation:
                // Only hit once, check if already hit
                return !HitTargets.Contains(target);
                
            case EDamageCasterHitMode.ContinuousWithCooldown:
                // Check cooldown timer
                if (TargetCooldowns.TryGetValue(target, out float remaining)) {
                    return remaining <= 0f;
                }
                return true; // First hit on this target
                
            default:
                return false;
        }
    }
    
    /// <summary>
    /// Record a successful hit
    /// </summary>
    public void RecordHit(Entity target, EDamageCasterHitMode mode, float cooldownDuration) {
        switch (mode) {
            case EDamageCasterHitMode.OncePerActivation:
                HitTargets.Add(target);
                break;
                
            case EDamageCasterHitMode.ContinuousWithCooldown:
                TargetCooldowns[target] = cooldownDuration;
                break;
        }
    }
    
    /// <summary>
    /// Update cooldown timers
    /// </summary>
    public void UpdateCooldowns(float deltaTime) {
        if (TargetCooldowns.Count == 0) return;
        
        List<Entity> toUpdate = new List<Entity>(TargetCooldowns.Keys);
        foreach (var target in toUpdate) {
            TargetCooldowns[target] -= deltaTime;
        }
    }
    
    /// <summary>
    /// Clear all hit records (called when ability deactivates)
    /// </summary>
    public void Clear() {
        HitTargets.Clear();
        TargetCooldowns.Clear();
    }
}

// Component that stores the ID reference to hit record data
public record struct DamageCasterHitRecord(int DataId) {
    public DamageCasterHitRecordData GetData() {
        return RefValueStorage<DamageCasterHitRecordData>.GetValue(DataId);
    }

	public bool IsHitAnyTarget() => GetData().HasHitAnyTarget();
}


public record struct DeadZone;


public readonly struct DamageInfo {

	public readonly float Damage;
	public readonly int DamageLevel;
	public readonly Vector2 DamageForce;

	public DamageInfo( float damage, Vector2 damageForce, int damageLevel = 0 ) {
		Damage = damage;
		DamageForce = damageForce;
		DamageLevel = damageLevel;
	}

}


public readonly record struct MessageTakeDamage( Entity? Source, Entity Target, DamageInfo DamageInfo );


public record struct DamageTaken( float Damage, int DamageLevel );


public record struct DamageTakenDeadZone;
