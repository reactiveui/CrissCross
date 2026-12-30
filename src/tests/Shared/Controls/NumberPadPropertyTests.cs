// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Button = Microsoft.UI.Xaml.Controls.Button;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Button = Microsoft.UI.Xaml.Controls.Button;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI.Controls;
using Button = System.Windows.Controls.Button;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using CrissCross.WPF.UI.Controls;
using Button = System.Windows.Controls.Button;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>NumberPad</c> and the data of its change events.</summary>
#if CRISSCROSS_WINUI
public sealed class NumberPadPropertyTests
#else
public sealed partial class NumberPadPropertyTests
#endif
{
    /// <summary>The number of generated cases that each build a keypad.</summary>
    internal const int Cases = 15;

    /// <summary>Verifies the keypad starts at the limit nearest to zero and disables its owner.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Initialization_StartsInsideTheRange()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[-9, 9], Gen.Int[0, 9], Drawn.Of).Sample(
                static (minimum, size) =>
                {
                    var owner = new KeypadOwner { Minimum = minimum, Maximum = minimum + size, Units = "mm" };
                    using var pad = new NumberPad(owner);
                    var expected = Math.Clamp(0, minimum, minimum + size);
                    return Is(pad, expected) && !owner.IsEnabled && Equals(pad.Unit.Content, "mm");
                },
                iter: Cases,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the change data keeps its values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ValueChangedEventArgs_KeepsItsValues()
    {
        Gen.Select(Gen.Bool, Gen.Double, Drawn.Of).Sample(static (user, value) =>
        {
            var args = new NumberPadValueChangedEventArgs(user, value);
            return args.UserChanged == user && BitConverter.DoubleToInt64Bits(args.Value) == BitConverter.DoubleToInt64Bits(value);
        });
        await Task.CompletedTask;
    }

    /// <summary>Checks the value the keypad shows.</summary>
    /// <param name="pad">The keypad.</param>
    /// <param name="expected">The expected value.</param>
    /// <returns>True when it is shown.</returns>
    internal static bool Is(NumberPad pad, double expected) =>
        pad.Value.Value is { } actual && DoubleComparison.AreClose(actual, expected);

    /// <summary>A keypad owner.</summary>
    internal sealed class KeypadOwner : INumberPadButton
    {
        /// <summary>Completes the next time <see cref="IsEnabled"/> is assigned, once a test has asked to be told.</summary>
        private TaskCompletionSource<bool>? _assigned;

        /// <inheritdoc/>
        public event EventHandler<NumberPadValueChangedEventArgs> ValueChanged
        {
            add => _ = value;
            remove => _ = value;
        }

        /// <inheritdoc/>
        public int DecimalPlaces { get; set; }

        /// <inheritdoc/>
        public bool IsEnabled
        {
            get;
            set
            {
                field = value;
                _ = _assigned?.TrySetResult(value);
            }
        }
        = true;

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

        /// <inheritdoc/>
        public void DisposeKeypad()
        {
        }

        /// <summary>Gets a task that completes the next time <see cref="IsEnabled"/> is assigned, with the value assigned.</summary>
        /// <returns>The task.</returns>
        internal Task<bool> NextAssignment()
        {
            _assigned = new(TaskCreationOptions.RunContinuationsAsynchronously);
            return _assigned.Task;
        }
    }
}
