using System.Numerics;
using Foster.Framework;
using MoonTools.ECS;
using SpotlightGameJam2025.Components;
using Transform = SpotlightGameJam2025.Components.Transform;


namespace SpotlightGameJam2025;

public static class GameplayEffectHelper {
	
	public static Entity AttackEffect( Vector2 position, World world ) {
		var entity = world.CreateEntity();
		entity.SetName( "AttackEff", world );
		world.Set( entity, new Transform( position: position, 0, scale: Vector2.One ) );
		world.Set( entity, new TransformMatrix() );
		var effectSprite = Assets.GetSprite( "effect" );
		var effectSpriteId = RefValueStorage< AseSprite >.GetID( effectSprite );
		var effectAnimationId = RefValueStorage< string >.GetID( "attack_effect" );
		world.Set( entity, new Components.Sprite( effectSpriteId ) );
		world.Set( entity, new SpriteTintColor( Color.White ) );
		world.Set( entity, new SpriteAnimationState( effectAnimationId, 0, false ) );
		return entity;
	}
	
	public static Entity RunEffect( Vector2 position, World world ) {
		var entity = world.CreateEntity();
		world.Set( entity, new Transform( position: position, 0, scale: Vector2.One ) );
		world.Set( entity, new TransformMatrix() );
		var effectSprite = Assets.GetSprite( "effect" );
		var effectSpriteId = RefValueStorage< AseSprite >.GetID( effectSprite );
		var effectAnimationId = RefValueStorage< string >.GetID( "run_effect" );
		world.Set( entity, new Components.Sprite( effectSpriteId ) );
		world.Set( entity, new SpriteTintColor( Color.White ) );
		world.Set( entity, new SpriteAnimationState( effectAnimationId, 0, false ) );
		world.Set( entity, new DestroyWhenSpriteAnimationFinish() );
		return entity;
	}

	public static Entity LevelUpEffect( Vector2 position, World world ) {
		var entity = world.CreateEntity();
		world.Set( entity, new Transform( position: position, 0, scale: Vector2.One ) );
		world.Set( entity, new TransformMatrix() );
		var effectSprite = Assets.GetSprite( "effect" );
		var effectSpriteId = RefValueStorage< AseSprite >.GetID( effectSprite );
		var effectAnimationId = RefValueStorage< string >.GetID( "level_up" );
		world.Set( entity, new Components.Sprite( effectSpriteId ) );
		world.Set( entity, new SpriteTintColor( Color.White ) );
		world.Set( entity, new SpriteAnimationState( effectAnimationId, 0, false ) );
		world.Set( entity, new DestroyWhenSpriteAnimationFinish() );
		return entity;
	}
	
}
