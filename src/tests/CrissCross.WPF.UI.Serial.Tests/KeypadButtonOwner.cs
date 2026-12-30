// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A button that opens a keypad, and tells a test when the keypad is done with it.</summary>
internal sealed class KeypadButtonOwner : System.Windows.Controls.Button, INumberPadButton
{
    /// <summary>Completes when the keypad enables the button again.</summary>
    private readonly TaskCompletionSource<bool> _released = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Initializes a new instance of the <see cref="KeypadButtonOwner"/> class.</summary>
    public KeypadButtonOwner() =>
        IsEnabledChanged += (_, args) =>
        {
            if (args.NewValue is true)
            {
                _ = _released.TrySetResult(true);
            }
        };

    /// <inheritdoc/>
    public event EventHandler<NumberPadValueChangedEventArgs> ValueChanged
    {
        add => _ = value;
        remove => _ = value;
    }

    /// <inheritdoc/>
    public int DecimalPlaces { get; set; }

    /// <inheritdoc/>
    public double? Maximum { get; set; }

    /// <inheritdoc/>
    public double? Minimum { get; set; }

    /// <inheritdoc/>
    public string Units { get; set; } = string.Empty;

    /// <inheritdoc/>
    public bool UnitsOnNewLine { get; set; }

    /// <inheritdoc/>
    public bool UserChanged { get; set; }

    /// <inheritdoc/>
    public double Value { get; set; }

    /// <inheritdoc/>
    public double EditedValue { get; set; }

    /// <inheritdoc/>
    public bool UseSeperateEditValue { get; set; }

    /// <inheritdoc/>
    public IObservable<NumberPadReading<double>> ValueDoubleObservable => null!;

    /// <inheritdoc/>
    public float ValueSingle => (float)Value;

    /// <inheritdoc/>
    public IObservable<NumberPadReading<float>> ValueSingleObservable => null!;

    /// <summary>Gets the number of times the keypad asked to be dropped.</summary>
    internal int Disposals { get; private set; }

    /// <summary>Gets a task that completes when the keypad enables the button again.</summary>
    internal Task Released => _released.Task;

    /// <inheritdoc/>
    public void DisposeKeypad() => Disposals++;
}
