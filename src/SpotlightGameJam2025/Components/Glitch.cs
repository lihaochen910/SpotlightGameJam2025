namespace SpotlightGameJam2025.Components;

public interface IGlitch;

public record struct TPoseGlitch : IGlitch;
public record struct HealthGlitch : IGlitch; // 血条变为负数
public record struct SpriteGlitch( float ApplyInterval = 1.5f, float ApplyDuration = 1f, float Timer = 0f ) : IGlitch {

	public bool IsActive() {
		// Check if the timer is within the active period
		return Timer >= ApplyInterval && Timer < ApplyInterval + ApplyDuration;
	}
	
} // Sprite变为电视雪花
public record struct PaBodyGlitch : IGlitch; // 霸体
