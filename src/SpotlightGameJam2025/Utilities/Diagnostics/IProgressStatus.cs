namespace Foster.Framework.Diagnostics;

/// <summary>
/// An event indicating the progress of an operation.
/// </summary>
public class ProgressStatusEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProgressStatusEventArgs"/> class.
    /// </summary>
    /// <param name="message">The message.</param>
    public ProgressStatusEventArgs(string message)
    {
        ArgumentNullException.ThrowIfNull(message);
        Message = message;
        StepCount = 1;
        HasKnownSteps = false;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProgressStatusEventArgs"/> class.
    /// </summary>
    /// <param name="message">The message.</param>
    /// <param name="currentStep">The current step.</param>
    /// <param name="stepCount">The step count.</param>
    public ProgressStatusEventArgs(string message, int currentStep, int stepCount)
    {
        ArgumentNullException.ThrowIfNull(message);
        if (currentStep < 0) throw new ArgumentOutOfRangeException(nameof(currentStep), "Expecting value >= 0");
        if (stepCount < 1) throw new ArgumentOutOfRangeException(nameof(stepCount), "Expecting value >= 1");
        Message = message;
        CurrentStep = currentStep;
        StepCount = stepCount;
        HasKnownSteps = true;
    }

    /// <summary>
    /// Gets or sets the message associated with the progress.
    /// </summary>
    /// <value>The message.</value>
    public string Message { get; }

    /// <summary>
    /// Gets or sets a value indicating whether this instance has known steps (<see cref="CurrentStep"/> and
    /// <see cref="StepCount"/> are valid).
    /// </summary>
    /// <value><c>true</c> if this instance has known steps; otherwise, <c>false</c>.</value>
    public bool HasKnownSteps { get; }

    /// <summary>
    /// Gets or sets the current index of the indicative step. See <see cref="StepCount"/> remarks.
    /// </summary>
    /// <value>The index of the step.</value>
    public int CurrentStep { get; }

    /// <summary>
    /// Gets or sets the step count used to indicate the number expected steps returned by this logger result. See remarks.
    /// </summary>
    /// <value>The step count, greater than 1. Default is 1</value>
    /// <exception cref="ArgumentOutOfRangeException">Expecting value >= 1;value</exception>
    /// <remarks>
    /// This property providea an estimation of the duration of an operation in terms of "step counts".
    /// The <see cref="CurrentStep"/> property returns the current step and gives indication about how much is still
    /// being processed.
    /// </remarks>
    public int StepCount { get; }
}


/// <summary>
/// Provides progress of an operation.
/// </summary>
public interface IProgressStatus
{
	// TODO: Current design is poor as it does not support recursive progress

	/// <summary>
	/// An event handler to notify the progress of an operation.
	/// </summary>
	event EventHandler<ProgressStatusEventArgs> ProgressChanged;

	/// <summary>
	/// Handles the <see cref="E:ProgressChanged" /> event.
	/// </summary>
	/// <param name="e">The <see cref="ProgressStatusEventArgs"/> instance containing the event data.</param>
	void OnProgressChanged(ProgressStatusEventArgs e);
}
