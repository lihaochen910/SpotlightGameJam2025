using SpotlightGameJam2025.Components;

namespace SpotlightGameJam2025.AI;

/// <summary>
/// Factory for creating different enemy AI configurations
/// </summary>
public static class EnemyAIFactory {
    
    /// <summary>
    /// Creates aggressive melee enemy AI
    /// Behavior: Chase when sees player, attack when close, flee when low health
    /// </summary>
    public static UtilityAI<AIContext> CreateAggressiveMeleeAI() {
        var reasoner = new HighestScoreReasoner<AIContext>();
        
        // Attack consideration: High score when close to player and healthy
        var attackConsideration = new AllOrNothingReturnFixedScoreConsideration<AIContext>( threshold: 0.5f, score: 3f )
            .AddAppraisal(new PlayerProximityAppraisal(maxDistance: 50f))  // Close range
            .AddAppraisal(new HealthAppraisal())                           // Healthy
            .AddAppraisal(new PlayerVisibilityAppraisal());                // Can see player
        attackConsideration.Name = "Attack";
        attackConsideration.Action = new AttackPlayerAction();
        
        // Chase consideration: Medium distance, can see player
        var chaseConsideration = new SumOfChildrenConsideration<AIContext>()
            .AddAppraisal(new PlayerProximityAppraisal(maxDistance: 200f))
            .AddAppraisal(new HealthAppraisal())
            .AddAppraisal(new PlayerVisibilityAppraisal());
        chaseConsideration.Name = "Chase";
        chaseConsideration.Action = new ChasePlayerAction();
        
        // Flee consideration: Low health
        var fleeConsideration = new AllOrNothingConsideration<AIContext>( threshold: 0.7f ) // Activate when health below 30%
            .AddAppraisal(new LowHealthAppraisal());  // Flee when health < 30%
        fleeConsideration.Name = "Flee";
        fleeConsideration.Action = new FleeFromPlayerAction();
        
        // Idle consideration (default)
        var idleConsideration = new FixedScoreConsideration<AIContext>();
        idleConsideration.Name = "Idle";
        idleConsideration.Action = new IdleAction();
        
        reasoner.AddConsideration(attackConsideration);
        reasoner.AddConsideration(chaseConsideration);
        reasoner.AddConsideration(fleeConsideration);
        reasoner.SetDefaultConsideration(idleConsideration);
        
        return new UtilityAI<AIContext>(new AIContext(), reasoner, updatePeriod: 0.5f);
    }
    
    /// <summary>
    /// Creates cautious ranged enemy AI
    /// Behavior: Keep distance, patrol when safe, flee when player gets close
    /// </summary>
    public static UtilityAI<AIContext> CreateCautiousRangedAI() {
        var reasoner = new HighestScoreReasoner<AIContext>();
        
        // Flee when player too close
        var fleeConsideration = new AllOrNothingConsideration<AIContext>( threshold: 0.6f ) // Flee when within 80 units
            .AddAppraisal(new PlayerProximityAppraisal(maxDistance: 80f));
        fleeConsideration.Action = new FleeFromPlayerAction();
        
        // Attack at medium range
        var attackConsideration = new SumOfChildrenConsideration<AIContext>()
            .AddAppraisal(new PlayerVisibilityAppraisal());
        attackConsideration.Action = new AttackPlayerAction();
        
        // Patrol when player not nearby
        var patrolConsideration = new FixedScoreConsideration<AIContext>(score: 0.3f);
        patrolConsideration.Action = new PatrolAction();
        
        // Idle default
        var idleConsideration = new FixedScoreConsideration<AIContext>();
        idleConsideration.Action = new IdleAction();
        
        reasoner.AddConsideration(fleeConsideration);
        reasoner.AddConsideration(attackConsideration);
        reasoner.AddConsideration(patrolConsideration);
        reasoner.SetDefaultConsideration(idleConsideration);
        
        return new UtilityAI<AIContext>(new AIContext(), reasoner, updatePeriod: 0.15f);
    }
    
    /// <summary>
    /// Creates tank enemy AI
    /// Behavior: Always chase player, never flee, prioritize staying on platform
    /// </summary>
    public static UtilityAI<AIContext> CreateTankAI() {
        var reasoner = new HighestScoreReasoner<AIContext>();
        
        // Attack when very close
        var attackConsideration = new AllOrNothingConsideration<AIContext>( threshold: 0.8f )
            .AddAppraisal(new PlayerProximityAppraisal(maxDistance: 40f))
            .AddAppraisal(new IsGroundedAppraisal());
        attackConsideration.Action = new AttackPlayerAction();
        
        // Chase player (high priority)
        var chaseConsideration = new SumOfChildrenConsideration<AIContext>()
            .AddAppraisal(new PlayerVisibilityAppraisal())
            .AddAppraisal(new FixedScoreAppraisal<AIContext>(score: 0.5f));  // Base priority
        chaseConsideration.Action = new ChasePlayerAction();
        
        // Idle default
        var idleConsideration = new FixedScoreConsideration<AIContext>();
        idleConsideration.Action = new IdleAction();
        
        reasoner.AddConsideration(attackConsideration);
        reasoner.AddConsideration(chaseConsideration);
        reasoner.SetDefaultConsideration(idleConsideration);
        
        return new UtilityAI<AIContext>(new AIContext(), reasoner, updatePeriod: 0.25f);
    }
    
}
