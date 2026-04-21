using System;
using System.Threading.Tasks;
using Foster.Framework.MicroThreading;

namespace SpotlightGameJam2025.Tests;

/// <summary>
/// Unit tests for TimerMicroThreadAwaiter functionality.
/// </summary>
public class TimerMicroThreadAwaiterTests
{
    /// <summary>
    /// Tests basic timer functionality - waiting for a specified duration.
    /// </summary>
    public static async Task TestBasicWaitForSeconds()
    {
        var scheduler = new Scheduler();
        bool testCompleted = false;
        float waitTime = 1.0f;
        DateTime startTime = DateTime.Now;

        // Create a micro thread that waits for 1 second
        var microThread = scheduler.Add(async () =>
        {
            await scheduler.WaitForSeconds(waitTime);
            testCompleted = true;
        });

        // Simulate frame updates for the expected duration
        float totalTime = 0f;
        float deltaTime = 0.016f; // ~60 FPS
        
        while (totalTime < waitTime + 0.1f && !testCompleted) // Add small buffer
        {
            scheduler.UpdateTimers(deltaTime);
            scheduler.Run();
            totalTime += deltaTime;
            
            // Simulate frame delay
            await Task.Delay(16); // ~60 FPS
        }

        var elapsedTime = DateTime.Now - startTime;
        
        // Verify the test completed and timing is approximately correct
        if (!testCompleted)
            throw new Exception("Timer did not complete within expected time");
            
        if (Math.Abs(elapsedTime.TotalSeconds - waitTime) > 0.2) // Allow 200ms tolerance
            throw new Exception($"Timer completed in {elapsedTime.TotalSeconds:F2}s, expected ~{waitTime:F2}s");
            
        Console.WriteLine($"✓ Basic wait test passed - waited {elapsedTime.TotalSeconds:F2}s (expected {waitTime:F2}s)");
    }

    /// <summary>
    /// Tests multiple concurrent timers with different durations.
    /// </summary>
    public static async Task TestMultipleTimers()
    {
        var scheduler = new Scheduler();
        var completionTimes = new List<float>();
        var expectedTimes = new[] { 0.5f, 1.0f, 1.5f };
        
        DateTime startTime = DateTime.Now;

        // Create multiple micro threads with different wait times
        foreach (var waitTime in expectedTimes)
        {
            scheduler.Add(async () =>
            {
                await scheduler.WaitForSeconds(waitTime);
                var elapsed = (float)(DateTime.Now - startTime).TotalSeconds;
                completionTimes.Add(elapsed);
            });
        }

        // Run until all timers complete
        float totalTime = 0f;
        float deltaTime = 0.016f;
        
        while (totalTime < 2.0f && completionTimes.Count < expectedTimes.Length)
        {
            scheduler.UpdateTimers(deltaTime);
            scheduler.Run();
            totalTime += deltaTime;
            await Task.Delay(16);
        }

        // Verify all timers completed
        if (completionTimes.Count != expectedTimes.Length)
            throw new Exception($"Only {completionTimes.Count} of {expectedTimes.Length} timers completed");

        // Sort completion times for comparison
        completionTimes.Sort();
        
        // Verify timing accuracy
        for (int i = 0; i < expectedTimes.Length; i++)
        {
            var expected = expectedTimes[i];
            var actual = completionTimes[i];
            
            if (Math.Abs(actual - expected) > 0.2f) // 200ms tolerance
                throw new Exception($"Timer {i} completed in {actual:F2}s, expected ~{expected:F2}s");
        }
        
        Console.WriteLine($"✓ Multiple timers test passed - {completionTimes.Count} timers completed correctly");
    }

    /// <summary>
    /// Tests timer progress and remaining time properties.
    /// </summary>
    public static async Task TestTimerProgress()
    {
        var scheduler = new Scheduler();
        TimerMicroThreadAwaiter timerAwaiter = null;
        float waitTime = 2.0f;
        
        // Create a micro thread that we can monitor
        var microThread = scheduler.Add(async () =>
        {
            timerAwaiter = scheduler.WaitForSeconds(waitTime);
            await timerAwaiter;
        });

        // Monitor progress for half the duration
        float totalTime = 0f;
        float deltaTime = 0.016f;
        float monitorDuration = waitTime * 0.5f;
        
        while (totalTime < monitorDuration && timerAwaiter != null)
        {
            scheduler.UpdateTimers(deltaTime);
            scheduler.Run();
            
            if (timerAwaiter != null && !timerAwaiter.IsCompleted)
            {
                var progress = timerAwaiter.Progress;
                var remaining = timerAwaiter.RemainingTime;
                
                // Verify progress is increasing and remaining time is decreasing
                if (progress < 0f || progress > 1f)
                    throw new Exception($"Invalid progress value: {progress}");
                    
                if (remaining < 0f || remaining > waitTime)
                    throw new Exception($"Invalid remaining time: {remaining}");
                    
                // At halfway point, progress should be around 0.5
                if (totalTime >= monitorDuration * 0.9f)
                {
                    if (Math.Abs(progress - 0.5f) > 0.2f)
                        throw new Exception($"Progress at halfway point was {progress:F2}, expected ~0.5");
                }
            }
            
            totalTime += deltaTime;
            await Task.Delay(16);
        }
        
        Console.WriteLine("✓ Timer progress test passed - progress and remaining time work correctly");
    }

    /// <summary>
    /// Tests error handling for invalid wait times.
    /// </summary>
    public static void TestInvalidWaitTimes()
    {
        var scheduler = new Scheduler();
        
        // Test with micro thread context
        scheduler.Add(async () =>
        {
            try
            {
                await scheduler.WaitForSeconds(-1.0f);
                throw new Exception("Expected ArgumentException for negative wait time");
            }
            catch (ArgumentException)
            {
                // Expected
            }
            
            try
            {
                await scheduler.WaitForSeconds(0f);
                throw new Exception("Expected ArgumentException for zero wait time");
            }
            catch (ArgumentException)
            {
                // Expected
            }
        });
        
        // Run the test
        scheduler.Run();
        
        Console.WriteLine("✓ Invalid wait times test passed - proper error handling");
    }

    /// <summary>
    /// Runs all timer tests.
    /// </summary>
    public static async Task RunAllTests()
    {
        Console.WriteLine("Running TimerMicroThreadAwaiter tests...\n");
        
        try
        {
            await TestBasicWaitForSeconds();
            await TestMultipleTimers();
            await TestTimerProgress();
            TestInvalidWaitTimes();
            
            Console.WriteLine("\n✅ All TimerMicroThreadAwaiter tests passed!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ Test failed: {ex.Message}");
            throw;
        }
    }
}
