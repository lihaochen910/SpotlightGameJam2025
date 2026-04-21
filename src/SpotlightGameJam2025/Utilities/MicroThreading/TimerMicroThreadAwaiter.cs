// Copyright (c) .NET Foundation and Contributors (https://dotnetfoundation.org/ & https://stride3d.net) and Silicon Studio Corp. (https://www.siliconstudio.co.jp)
// Distributed under the MIT license. See the LICENSE.md file in the project root for more information.

using System.Runtime.CompilerServices;

namespace Foster.Framework.MicroThreading;

/// <summary>
/// Provides a time-based awaiter for MicroThreads that completes after a specified duration.
/// </summary>
public class TimerMicroThreadAwaiter : ICriticalNotifyCompletion
{
    private static readonly List<TimerMicroThreadAwaiter> pool = [];

    private bool isCompleted;
    private float targetTime;
    private float currentTime;

    internal MicroThread MicroThread;
    internal Action Continuation;

    /// <summary>
    /// Creates a new TimerMicroThreadAwaiter from the pool or creates a new instance.
    /// </summary>
    /// <param name="microThread">The micro thread that will wait.</param>
    /// <param name="waitTime">The time to wait in seconds.</param>
    /// <returns>A TimerMicroThreadAwaiter instance.</returns>
    public static TimerMicroThreadAwaiter New(MicroThread microThread, float waitTime)
    {
        lock (pool)
        {
            if (pool.Count > 0)
            {
                var index = pool.Count - 1;
                var lastItem = pool[index];
                pool.RemoveAt(index);

                lastItem.MicroThread = microThread;
                lastItem.targetTime = waitTime;
                lastItem.currentTime = 0f;
                lastItem.isCompleted = false;

                return lastItem;
            }

            return new TimerMicroThreadAwaiter(microThread, waitTime);
        }
    }

    /// <summary>
    /// Initializes a new instance of the TimerMicroThreadAwaiter class.
    /// </summary>
    /// <param name="microThread">The micro thread that will wait.</param>
    /// <param name="waitTime">The time to wait in seconds.</param>
    public TimerMicroThreadAwaiter(MicroThread microThread, float waitTime)
    {
        MicroThread = microThread;
        targetTime = waitTime;
        currentTime = 0f;
        isCompleted = false;
    }

    /// <summary>
    /// Updates the timer with the elapsed time.
    /// </summary>
    /// <param name="deltaTime">The elapsed time since last update in seconds.</param>
    /// <returns>True if the timer has completed, false otherwise.</returns>
    public bool Update(float deltaTime)
    {
        if (isCompleted)
            return true;

        currentTime += deltaTime;
        
        if (currentTime >= targetTime)
        {
            isCompleted = true;
            // Schedule the continuation to resume the micro thread
            MicroThread.ScheduleContinuation(ScheduleMode.Last, Continuation);
            return true;
        }

        return false;
    }

    public TimerMicroThreadAwaiter GetAwaiter()
    {
        return this;
    }

    public void OnCompleted(Action continuation)
    {
        Continuation = continuation;
    }

    public void UnsafeOnCompleted(Action continuation)
    {
        Continuation = continuation;
    }

    public void GetResult()
    {
        // Check if the micro thread was cancelled
        MicroThread.CancellationToken.ThrowIfCancellationRequested();

        // After result has been taken, we can reuse this item, so put it in the pool
        lock (pool)
        {
            if (pool.Count < 4096)
            {
                isCompleted = false;
                MicroThread = null;
                Continuation = null;
                targetTime = 0f;
                currentTime = 0f;
                pool.Add(this);
            }
        }
    }

    public bool IsCompleted
    {
        get { return isCompleted || MicroThread is { IsOver: true }; }
        set { isCompleted = value; }
    }

    /// <summary>
    /// Gets the remaining time in seconds.
    /// </summary>
    public float RemainingTime => Math.Max(0f, targetTime - currentTime);

    /// <summary>
    /// Gets the progress of the timer (0.0 to 1.0).
    /// </summary>
    public float Progress => targetTime > 0f ? Math.Min(1f, currentTime / targetTime) : 1f;
}
