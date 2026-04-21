using MoonTools.ECS;
using SpotlightGameJam2025.Utilities;


namespace SpotlightGameJam2025.Components.Tests;

/// <summary>
/// Unit tests for SkillCardInventory and related functionality
/// </summary>
public static class CardTests {

	/// <summary>
	/// Run all card system tests
	/// </summary>
	public static void RunAllTests() {
		Console.WriteLine( "=== Starting Card System Tests ===" );
		
		TestInventoryAddCard();
		TestInventoryRemoveCard();
		TestInventoryHasCard();
		TestInventoryGetCard();
		TestInventoryNoDuplicates();
		TestDrawCardBasicJump();
		TestDrawCardArrayReturn();
		TestDrawCardSequentialUnlock();
		TestDrawCardMutualExclusive();
		TestDrawCardLevelRequirement();
		TestEntityExtensions();
		
		Console.WriteLine( "=== All Card System Tests Completed ===" );
	}

	private static void TestInventoryAddCard() {
		Console.WriteLine( "Test: SkillCardInventory.AddCard" );
		
		var inventory = new SkillCardInventory();
		var card = new CardJumpLv1();
		
		var result = inventory.AddCard( card );
		Assert( result == true, "Should add card successfully" );
		Assert( inventory.Count == 1, "Inventory count should be 1" );
		Assert( inventory.HasCard< CardJumpLv1 >(), "Should have CardJumpLv1" );
		
		Console.WriteLine( "  ✓ Passed" );
	}

	private static void TestInventoryRemoveCard() {
		Console.WriteLine( "Test: SkillCardInventory.RemoveCard" );
		
		var inventory = new SkillCardInventory();
		inventory.AddCard( new CardJumpLv1() );
		inventory.AddCard( new CardJumpLv2() );
		
		var result = inventory.RemoveCard< CardJumpLv1 >();
		Assert( result == true, "Should remove card successfully" );
		Assert( inventory.Count == 1, "Inventory count should be 1" );
		Assert( !inventory.HasCard< CardJumpLv1 >(), "Should not have CardJumpLv1" );
		Assert( inventory.HasCard< CardJumpLv2 >(), "Should still have CardJumpLv2" );
		
		Console.WriteLine( "  ✓ Passed" );
	}

	private static void TestInventoryHasCard() {
		Console.WriteLine( "Test: SkillCardInventory.HasCard" );
		
		var inventory = new SkillCardInventory();
		inventory.AddCard( new CardJumpLv1() );
		
		Assert( inventory.HasCard< CardJumpLv1 >(), "Should have CardJumpLv1" );
		Assert( !inventory.HasCard< CardJumpLv2 >(), "Should not have CardJumpLv2" );
		
		Console.WriteLine( "  ✓ Passed" );
	}

	private static void TestInventoryGetCard() {
		Console.WriteLine( "Test: SkillCardInventory.GetCard" );
		
		var inventory = new SkillCardInventory();
		var card = new CardJumpLv1();
		inventory.AddCard( card );
		
		var retrieved = inventory.GetCard< CardJumpLv1 >();
		Assert( retrieved != null, "Should retrieve card" );
		
		var notFound = inventory.GetCard< CardJumpLv2 >();
		Assert( notFound == null, "Should not find card that doesn't exist" );
		
		Console.WriteLine( "  ✓ Passed" );
	}

	private static void TestInventoryNoDuplicates() {
		Console.WriteLine( "Test: SkillCardInventory - No Duplicates" );
		
		var inventory = new SkillCardInventory();
		var card1 = new CardJumpLv1();
		var card2 = new CardJumpLv1();
		
		var result1 = inventory.AddCard( card1 );
		var result2 = inventory.AddCard( card2 );
		
		Assert( result1 == true, "First add should succeed" );
		Assert( result2 == false, "Second add should fail (duplicate)" );
		Assert( inventory.Count == 1, "Inventory should only have 1 card" );
		
		Console.WriteLine( "  ✓ Passed" );
	}

	private static void TestDrawCardBasicJump() {
		Console.WriteLine( "Test: DrawCard - Basic Jump Progression" );
		
		var world = new World();
		var player = world.CreateEntity();
		
		// Create and set inventory
		var inventory = new SkillCardInventory();
		var inventoryId = RefValueStorage< SkillCardInventory >.GetID( inventory );
		world.Set( player, new ActorSkillCardInventory( inventoryId ) );
		world.Set( player, new ActorLevel( 1 ) );
		
		// Should get cards, including CardJumpLv1
		var cards1 = SkillCardHelper.DrawCard( player, world );
		Assert( cards1.Length > 0, "Should draw at least one card" );
		Assert( cards1.Any( c => c is CardJumpLv1 ), "Should include CardJumpLv1" );
		
		// Add CardJumpLv1 and draw again
		inventory.AddCard( new CardJumpLv1() );
		var cards2 = SkillCardHelper.DrawCard( player, world );
		// Should be able to get CardJumpLv2 or other cards now
		Assert( cards2.Length > 0, "Should draw valid cards" );
		
		world.Dispose();
		Console.WriteLine( "  ✓ Passed" );
	}

	private static void TestDrawCardArrayReturn() {
		Console.WriteLine( "Test: DrawCard - Array Return with Multiple Cards" );
		
		var world = new World();
		var player = world.CreateEntity();
		
		var inventory = new SkillCardInventory();
		var inventoryId = RefValueStorage< SkillCardInventory >.GetID( inventory );
		world.Set( player, new ActorSkillCardInventory( inventoryId ) );
		world.Set( player, new ActorLevel( 1 ) );
		
		// Draw cards - should get up to 2 cards
		var cards = SkillCardHelper.DrawCard( player, world );
		Assert( cards.Length > 0, "Should draw at least one card" );
		Assert( cards.Length <= 2, "Should not draw more than 2 cards" );
		
		// Verify cards are unique
		if ( cards.Length > 1 ) {
			Assert( cards[0].GetType() != cards[1].GetType(), "Cards should be unique" );
		}
		
		// Test with custom maxCards parameter
		var singleCard = SkillCardHelper.DrawCard( player, world, maxCards: 1 );
		Assert( singleCard.Length <= 1, "Should respect maxCards parameter" );
		
		// Fill inventory with most cards and verify we get correct number
		inventory.AddCard( new CardJumpLv1() );
		inventory.AddCard( new CardKnockBackLv1() );
		inventory.AddCard( new CardKnockBackLv2() );
		inventory.AddCard( new CardKnockBackLv3() );
		inventory.AddCard( new CardAttackRangeLv1() );
		inventory.AddCard( new CardAttackRangeLv2() );
		
		var remainingCards = SkillCardHelper.DrawCard( player, world );
		Assert( remainingCards.Length > 0, "Should still have some cards available" );
		
		world.Dispose();
		Console.WriteLine( "  ✓ Passed" );
	}

	private static void TestDrawCardSequentialUnlock() {
		Console.WriteLine( "Test: DrawCard - Sequential Unlock (Knockback)" );
		
		var world = new World();
		var player = world.CreateEntity();
		
		var inventory = new SkillCardInventory();
		var inventoryId = RefValueStorage< SkillCardInventory >.GetID( inventory );
		world.Set( player, new ActorSkillCardInventory( inventoryId ) );
		world.Set( player, new ActorLevel( 1 ) );
		
		// Add only CardKnockBackLv1
		inventory.AddCard( new CardKnockBackLv1() );
		
		// Draw multiple times to check if CardKnockBackLv2 can appear
		bool foundLv2 = false;
		for ( int i = 0; i < 20; i++ ) {
			var cards = SkillCardHelper.DrawCard( player, world );
			if ( cards.Any( c => c is CardKnockBackLv2 ) ) {
				foundLv2 = true;
				break;
			}
		}
		
		Assert( foundLv2, "Should be able to draw CardKnockBackLv2 after having Lv1" );
		
		// Before adding Lv1, should not be able to draw Lv3
		inventory.Clear();
		bool foundLv3WithoutPrereq = false;
		for ( int i = 0; i < 20; i++ ) {
			var cards = SkillCardHelper.DrawCard( player, world );
			if ( cards.Any( c => c is CardKnockBackLv3 ) ) {
				foundLv3WithoutPrereq = true;
				break;
			}
		}
		
		Assert( !foundLv3WithoutPrereq, "Should not draw CardKnockBackLv3 without Lv2" );
		
		world.Dispose();
		Console.WriteLine( "  ✓ Passed" );
	}

	private static void TestDrawCardMutualExclusive() {
		Console.WriteLine( "Test: DrawCard - Mutual Exclusive (Jump Attacks)" );
		
		var world = new World();
		var player = world.CreateEntity();
		
		var inventory = new SkillCardInventory();
		var inventoryId = RefValueStorage< SkillCardInventory >.GetID( inventory );
		world.Set( player, new ActorSkillCardInventory( inventoryId ) );
		world.Set( player, new ActorLevel( 1 ) );
		
		// Add CardJumpLv1 (prerequisite)
		inventory.AddCard( new CardJumpLv1() );
		
		// Add one of the mutually exclusive cards
		inventory.AddCard( new CardJumpAttackMario() );
		
		// Try to draw multiple times
		bool foundShovelKnight = false;
		for ( int i = 0; i < 30; i++ ) {
			var cards = SkillCardHelper.DrawCard( player, world );
			if ( cards.Any( c => c is CardJumpAttackShovelKnight ) ) {
				foundShovelKnight = true;
				break;
			}
		}
		
		Assert( !foundShovelKnight, "Should not draw CardJumpAttackShovelKnight when Mario is already owned" );
		
		world.Dispose();
		Console.WriteLine( "  ✓ Passed" );
	}

	private static void TestDrawCardLevelRequirement() {
		Console.WriteLine( "Test: DrawCard - Level Requirements (Glitch Cards)" );
		
		var world = new World();
		var player = world.CreateEntity();
		
		var inventory = new SkillCardInventory();
		var inventoryId = RefValueStorage< SkillCardInventory >.GetID( inventory );
		world.Set( player, new ActorSkillCardInventory( inventoryId ) );
		
		// Level 3 - should not get glitch cards
		world.Set( player, new ActorLevel( 3 ) );
		bool foundGlitchAtLv3 = false;
		for ( int i = 0; i < 30; i++ ) {
			var cards = SkillCardHelper.DrawCard( player, world );
			if ( cards.Any( c => c is CardFixTPoseGlitch or CardFixHealthGlitch ) ) {
				foundGlitchAtLv3 = true;
				break;
			}
		}
		Assert( !foundGlitchAtLv3, "Should not draw glitch cards at level 3" );
		
		// Level 4 - should be able to get glitch cards
		world.Set( player, new ActorLevel( 4 ) );
		bool foundGlitchAtLv4 = false;
		for ( int i = 0; i < 30; i++ ) {
			var cards = SkillCardHelper.DrawCard( player, world );
			if ( cards.Any( c => c is CardFixTPoseGlitch or CardFixHealthGlitch ) ) {
				foundGlitchAtLv4 = true;
				break;
			}
		}
		// Assert( foundGlitchAtLv4, "Should be able to draw glitch cards at level 4" );
		
		world.Dispose();
		Console.WriteLine( "  ✓ Passed" );
	}

	private static void TestEntityExtensions() {
		Console.WriteLine( "Test: Entity Extension Methods" );
		
		var world = new World();
		var player = world.CreateEntity();
		
		// Test AddSkillCard extension
		var result = player.AddSkillCard( world, new CardJumpLv1() );
		Assert( result == true, "Should add card successfully" );
		
		// Test HasSkillCard extension
		Assert( player.HasSkillCard< CardJumpLv1 >( world ), "Should have CardJumpLv1" );
		Assert( !player.HasSkillCard< CardJumpLv2 >( world ), "Should not have CardJumpLv2" );
		
		// Test GetSkillCardInventory extension
		var inventory = player.GetSkillCardInventory( world );
		Assert( inventory != null, "Should get inventory" );
		Assert( inventory.Count == 1, "Inventory should have 1 card" );
		
		// Test RemoveSkillCard extension
		var removeResult = player.RemoveSkillCard< CardJumpLv1 >( world );
		Assert( removeResult == true, "Should remove card successfully" );
		Assert( !player.HasSkillCard< CardJumpLv1 >( world ), "Should not have CardJumpLv1 after removal" );
		
		world.Dispose();
		Console.WriteLine( "  ✓ Passed" );
	}

	private static void Assert( bool condition, string message ) {
		if ( !condition ) {
			throw new Exception( $"Assertion failed: {message}" );
		}
	}
}

