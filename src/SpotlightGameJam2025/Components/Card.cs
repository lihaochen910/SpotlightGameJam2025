using Foster.Framework;
using MoonTools.ECS;


namespace SpotlightGameJam2025.Components;

/// <summary>
/// Stores a collection of skill cards, ensuring only one instance of each type exists
/// </summary>
public class SkillCardInventory {
	
	private readonly HashSet<Type> _cardTypes = new();
	private readonly List<ISkillCard> _cards = new();

	/// <summary>
	/// Adds a skill card to the inventory. Returns true if added, false if the card type already exists.
	/// </summary>
	public bool AddCard( ISkillCard card ) {
		var cardType = card.GetType();
		if ( _cardTypes.Contains( cardType ) ) {
			return false;
		}

		_cardTypes.Add( cardType );
		_cards.Add( card );
		return true;
	}

	/// <summary>
	/// Removes a skill card from the inventory by type. Returns true if removed successfully.
	/// </summary>
	public bool RemoveCard< T >() where T : ISkillCard {
		var cardType = typeof( T );
		if ( !_cardTypes.Contains( cardType ) ) {
			return false;
		}

		_cardTypes.Remove( cardType );
		_cards.RemoveAll( card => card.GetType() == cardType );
		return true;
	}

	/// <summary>
	/// Removes a skill card from the inventory. Returns true if removed successfully.
	/// </summary>
	public bool RemoveCard( ISkillCard card ) {
		var cardType = card.GetType();
		if ( !_cardTypes.Contains( cardType ) ) {
			return false;
		}

		_cardTypes.Remove( cardType );
		_cards.RemoveAll( c => c.GetType() == cardType );
		return true;
	}

	/// <summary>
	/// Checks if the inventory contains a specific card type
	/// </summary>
	public bool HasCard< T >() where T : ISkillCard {
		return _cardTypes.Contains( typeof( T ) );
	}
	
	/// <summary>
	/// Gets a card of specific type if it exists
	/// </summary>
	public T? GetCard< T >() where T : struct, ISkillCard {
		var cardType = typeof( T );
		var card = _cards.FirstOrDefault( c => c.GetType() == cardType );
		return card is T typedCard ? typedCard : null;
	}

	/// <summary>
	/// Gets all cards in the inventory
	/// </summary>
	public IReadOnlyList< ISkillCard > GetAllCards() => _cards.AsReadOnly();

	/// <summary>
	/// Clears all cards from the inventory
	/// </summary>
	public void Clear() {
		_cardTypes.Clear();
		_cards.Clear();
	}

	/// <summary>
	/// Gets the count of cards in the inventory
	/// </summary>
	public int Count => _cards.Count;
}

/// <summary>
/// Component that references a SkillCardInventory stored in RefValueStorage
/// </summary>
public record struct ActorSkillCardInventory( int Id );

public interface ISkillCard;


public record struct CardJumpLv1 : ISkillCard;
public record struct CardJumpLv2 : ISkillCard;
public record struct CardJumpAttackMario : ISkillCard;
public record struct CardJumpAttackMarioBoostLv1 : ISkillCard; // 增加击退距离
public record struct CardJumpAttackMarioBoostLv2 : ISkillCard; // 增加判定范围
public record struct CardJumpAttackShovelKnight : ISkillCard;         // 跳跃中按下攻击键触发攻击
public record struct CardJumpAttackShovelKnightBoostLv1 : ISkillCard; // 跳跃中按下方向键下也可以触发攻击
public record struct CardJumpAttackShovelKnightBoostLv2 : ISkillCard; // 攻击命中后会弹起目标

public record struct CardKnockBackLv1 : ISkillCard;
public record struct CardKnockBackLv2 : ISkillCard;
public record struct CardKnockBackLv3 : ISkillCard;


public record struct CardKnockUpLv1 : ISkillCard;
public record struct CardKnockUpLv2 : ISkillCard;

public record struct CardAttackRangeLv1 : ISkillCard;
public record struct CardAttackRangeLv2 : ISkillCard;

public record struct CardFixTPoseGlitch : ISkillCard;
public record struct CardFixHealthGlitch : ISkillCard;
public record struct CardFixSpriteGlitch : ISkillCard;
public record struct CardSpriteGlitchForPlayer : ISkillCard;


public static class SkillCardHelper {

	public static string GetSkillCardName( ISkillCard skillCard ) {
		switch ( skillCard ) {
			case CardJumpLv1:                        return "跳跃 Lv1";
			case CardJumpLv2:                        return "跳跃 Lv2";
			case CardJumpAttackMario:                return "跳跃攻击类型1";
			case CardJumpAttackMarioBoostLv1:        return "跳跃攻击类型1强化 Lv1";
			case CardJumpAttackMarioBoostLv2:        return "跳跃攻击类型1强化 Lv2";
			case CardJumpAttackShovelKnight:         return "跳跃攻击类型2";
			case CardJumpAttackShovelKnightBoostLv1: return "跳跃攻击类型2强化 Lv1";
			case CardJumpAttackShovelKnightBoostLv2: return "跳跃攻击类型2强化 Lv2";
			case CardKnockBackLv1:                   return "攻击击退能力 Lv1";
			case CardKnockBackLv2:                   return "攻击击退能力 Lv2";
			case CardKnockBackLv3:                   return "攻击击退能力 Lv3";
			case CardKnockUpLv1:                     return "攻击击飞能力 Lv1";
			case CardKnockUpLv2:                     return "攻击击飞能力 Lv2";
			case CardAttackRangeLv1:                 return "攻击距离强化 Lv1";
			case CardAttackRangeLv2:                 return "攻击距离强化 Lv2";
			case CardFixTPoseGlitch:                 return "修复T-Pose故障";
			case CardFixHealthGlitch:                return "修复怪物生命值故障";
			case CardFixSpriteGlitch:                return "修复怪物贴图故障";
			case CardSpriteGlitchForPlayer:          return "获得贴图故障";
			default:                                 return null;
		}
	}

	public static string GetSkillCardDescription( ISkillCard skillCard ) {
		switch ( skillCard ) {
			case CardJumpLv1:                        return "解锁跳跃能力";
			case CardJumpLv2:                        return "解锁二段跳跃";
			case CardJumpAttackMario:                return "跳跃时按下攻击键，将会释放强力下落攻击";
			case CardJumpAttackMarioBoostLv1:        return "强化跳跃攻击击退距离";
			case CardJumpAttackMarioBoostLv2:        return "强化跳跃攻击落地时产生冲击，范围大";
			case CardJumpAttackShovelKnight:         return "跳跃时按下攻击键，触发攻击，命中后会弹起";
			case CardJumpAttackShovelKnightBoostLv1: return "跳跃时按下方向键下也可以触发攻击，并且会使其弹起";
			case CardJumpAttackShovelKnightBoostLv2: return "强化跳跃攻击的判定范围";
			case CardKnockBackLv1:                   return "小幅加强攻击击退距离";
			case CardKnockBackLv2:                   return "中幅加强攻击击退距离";
			case CardKnockBackLv3:                   return "巨幅加强攻击击退距离";
			case CardKnockUpLv1:                     return "小幅增加攻击击飞能力";
			case CardKnockUpLv2:                     return "大幅增加攻击击飞能力";
			case CardAttackRangeLv1:                 return "小幅增加攻击判定范围";
			case CardAttackRangeLv2:                 return "大幅增加攻击判定范围，并且可以看见攻击判定范围";
			case CardFixTPoseGlitch:                 return "修复某些怪物的T-Pose故障";
			case CardFixHealthGlitch:                return "现在可以正常击杀某些带有生命值故障的怪物";
			case CardFixSpriteGlitch:                return "现在可以对带有贴图故障的怪物造成正确伤害";
			case CardSpriteGlitchForPlayer:          return "玩家贴图会间歇性故障，故障时免疫伤害";
			default:                                 return null;
		}
	}

	/// <summary>
	/// Draws up to two random cards based on player's current cards and level.
	/// Returns an array of 0-2 cards. Cards are guaranteed to be unique and can be mutually exclusive.
	/// </summary>
	public static ISkillCard[] DrawCard( Entity player, World world, int maxCards = 2 ) {
		// Get player's inventory
		if ( !world.Has< ActorSkillCardInventory >( player ) ) {
			return Array.Empty< ISkillCard >();
		}

		var inventoryComponent = world.Get< ActorSkillCardInventory >( player );
		var inventory = RefValueStorage< SkillCardInventory >.GetValue( inventoryComponent.Id );

		// Get player level (default to 1 if not available)
		int playerLevel = 1;
		if ( world.Has< ActorLevel >( player ) ) {
			playerLevel = world.Get< ActorLevel >( player ).Value;
		}

		// Build list of available cards based on rules
		var availableCards = new List< ISkillCard >();

		// Basic jump cards
		if ( !inventory.HasCard< CardJumpLv1 >() ) {
			availableCards.Add( new CardJumpLv1() );
		}
		// if ( inventory.HasCard< CardJumpLv1 >() && !inventory.HasCard< CardJumpLv2 >() ) {
		// 	availableCards.Add( new CardJumpLv2() );
		// }

		// Jump attack cards (mutually exclusive, require CardJumpLv1)
		if ( inventory.HasCard< CardJumpLv1 >() ) {
			if ( !inventory.HasCard< CardJumpAttackMario >() && !inventory.HasCard< CardJumpAttackShovelKnight >() ) {
				availableCards.Add( new CardJumpAttackMario() );
				availableCards.Add( new CardJumpAttackShovelKnight() );
			}
			
			if ( inventory.HasCard< CardJumpAttackMario >() ) {
				if ( !inventory.HasCard< CardJumpAttackMarioBoostLv1 >() ) {
					availableCards.Add( new CardJumpAttackMarioBoostLv1() );
				}
				if ( inventory.HasCard< CardJumpAttackMarioBoostLv1 >() && !inventory.HasCard< CardJumpAttackMarioBoostLv2 >() ) {
					availableCards.Add( new CardJumpAttackMarioBoostLv2() );
				}
			}

			if ( inventory.HasCard< CardJumpAttackShovelKnight >() ) {
				if ( !inventory.HasCard< CardJumpAttackShovelKnightBoostLv1 >() ) {
					availableCards.Add( new CardJumpAttackShovelKnightBoostLv1() );
				}
				if ( inventory.HasCard< CardJumpAttackShovelKnightBoostLv1 >() && !inventory.HasCard< CardJumpAttackShovelKnightBoostLv2 >() ) {
					availableCards.Add( new CardJumpAttackShovelKnightBoostLv2() );
				}
			}
		}

		// Knockback cards (sequential unlocking)
		if ( !inventory.HasCard< CardKnockBackLv1 >() ) {
			availableCards.Add( new CardKnockBackLv1() );
		}
		if ( inventory.HasCard< CardKnockBackLv1 >() && !inventory.HasCard< CardKnockBackLv2 >() ) {
			availableCards.Add( new CardKnockBackLv2() );
		}
		if ( inventory.HasCard< CardKnockBackLv2 >() && !inventory.HasCard< CardKnockBackLv3 >() ) {
			availableCards.Add( new CardKnockBackLv3() );
		}
		
		// KnockUp cards
		if ( !inventory.HasCard< CardKnockUpLv1 >() ) {
			availableCards.Add( new CardKnockUpLv1() );
		}
		if ( inventory.HasCard< CardKnockUpLv1 >() && !inventory.HasCard< CardKnockUpLv2 >() ) {
			availableCards.Add( new CardKnockUpLv2() );
		}

		// Attack range cards
		if ( !inventory.HasCard< CardAttackRangeLv1 >() ) {
			availableCards.Add( new CardAttackRangeLv1() );
		}
		if ( inventory.HasCard< CardAttackRangeLv1 >() && !inventory.HasCard< CardAttackRangeLv2 >() ) {
			availableCards.Add( new CardAttackRangeLv2() );
		}

		// Glitch fix cards
		if ( playerLevel > 2 ) {
			if ( !inventory.HasCard< CardFixTPoseGlitch >() ) {
				availableCards.Add( new CardFixTPoseGlitch() );
			}
			if ( !inventory.HasCard< CardFixHealthGlitch >() ) {
				availableCards.Add( new CardFixHealthGlitch() );
			}
			if ( !inventory.HasCard< CardFixSpriteGlitch >() ) {
				availableCards.Add( new CardFixSpriteGlitch() );
			}
			if ( inventory.HasCard< CardFixSpriteGlitch >() && !inventory.HasCard< CardSpriteGlitchForPlayer >() ) {
				availableCards.Add( new CardSpriteGlitchForPlayer() );
			}
		}

		// Return empty array if no cards are available
		if ( availableCards.Count == 0 ) {
			return Array.Empty< ISkillCard >();
		}

		// Shuffle and select up to maxCards unique cards
		// var shuffledCards = Rng.Randomized().Shuffle( availableCards );
		var count = Math.Min( maxCards, availableCards.Count );
		
		var result = new ISkillCard[count];
		for ( var i = 0; i < count; i++ ) {
			result[i] = availableCards[i];
		}

		return result;
	}

	/// <summary>
	/// Extension method to check if an entity has a specific skill card
	/// </summary>
	public static bool HasSkillCard< T >( this Entity entity, World world ) where T : ISkillCard {
		if ( !world.Has< ActorSkillCardInventory >( entity ) ) {
			return false;
		}

		var inventoryComponent = world.Get< ActorSkillCardInventory >( entity );
		var inventory = RefValueStorage< SkillCardInventory >.GetValue( inventoryComponent.Id );
		return inventory.HasCard< T >();
	}

	/// <summary>
	/// Extension method to get the skill card inventory of an entity
	/// </summary>
	public static SkillCardInventory? GetSkillCardInventory( this Entity entity, World world ) {
		if ( !world.Has< ActorSkillCardInventory >( entity ) ) {
			return null;
		}

		var inventoryComponent = world.Get< ActorSkillCardInventory >( entity );
		return RefValueStorage< SkillCardInventory >.GetValue( inventoryComponent.Id );
	}

	/// <summary>
	/// Extension method to add a skill card to an entity
	/// </summary>
	public static bool AddSkillCard( this Entity entity, World world, ISkillCard card ) {
		if ( !world.Has< ActorSkillCardInventory >( entity ) ) {
			// Create new inventory if it doesn't exist
			var newInventory = new SkillCardInventory();
			newInventory.AddCard( card );
			var inventoryId = RefValueStorage< SkillCardInventory >.GetID( newInventory );
			world.Set( entity, new ActorSkillCardInventory( inventoryId ) );
			return true;
		}

		if ( card is CardSpriteGlitchForPlayer && world.Has< Player >( entity ) ) {
			world.Set( entity, new SpriteGlitch( ApplyInterval: 3f, ApplyDuration: 1f ) );
		}

		var inventoryComponent = world.Get< ActorSkillCardInventory >( entity );
		var inventory = RefValueStorage< SkillCardInventory >.GetValue( inventoryComponent.Id );
		return inventory.AddCard( card );
	}

	/// <summary>
	/// Extension method to remove a skill card from an entity
	/// </summary>
	public static bool RemoveSkillCard< T >( this Entity entity, World world ) where T : ISkillCard {
		if ( !world.Has< ActorSkillCardInventory >( entity ) ) {
			return false;
		}

		var inventoryComponent = world.Get< ActorSkillCardInventory >( entity );
		var inventory = RefValueStorage< SkillCardInventory >.GetValue( inventoryComponent.Id );
		return inventory.RemoveCard< T >();
	}
	
}
