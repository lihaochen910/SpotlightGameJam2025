namespace SpotlightGameJam2025.Components;

public enum EEnemyState {
	Idle,
	Walk,
	Run,
	Drop,
	DropEnd,
	
	AttackStart_01,
	Attack_01,
	
	TPose,
	
	Hurt_01,
	Hurt_02,
	Dying,
	Dead

}


public readonly record struct Enemy;

public readonly record struct Enemy01StateController; // 死亡后故障怪
public readonly record struct Enemy02StateController;
public readonly record struct Enemy03StateController;
public readonly record struct Enemy04StateController;
public readonly record struct Enemy05StateController;

public readonly record struct EnemyInput;

public record struct EnemyState( EEnemyState Value );

public readonly record struct EnemyStateTransitionPending( EEnemyState To, bool Force = false );


public record struct EnemySpawner( float SpawnInterval, int MaxEnemyCount );
public record struct EnemySpawnerState( float Time, int EnemyCount = 0 );

