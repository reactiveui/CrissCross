// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the value, caption and keypad of <c>NumericPushButton</c>.</summary>
public sealed partial class NumericPushButtonPropertyTests
{
    /// <summary>The largest generated value.</summary>
    private const int Range = 100;

    /// <summary>The largest value the button under test accepts.</summary>
    private const int Limit = 50;

    /// <summary>The longest wait for a keypad, in seconds.</summary>
    private const int KeypadSeconds = 30;

    /// <summary>Verifies values inside the limits are published and captioned, and others are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Value_IsKeptInsideTheLimits()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[-Range, Range].Array[1, 6], Gen.Bool, Drawn.Of).Sample(
                static (values, newLine) =>
                {
                    using var button = new ProbeButton { Minimum = -Limit, Maximum = Limit, Units = "mm", UnitsOnNewLine = newLine };
                    List<double> published = [];
                    List<float> singles = [];
                    List<double> raised = [];
                    using var doubles = button.ValueDoubleObservable.Subscribe(new ActionObserver<NumberPadReading<double>>(x => published.Add(x.Value)));
                    using var floats = button.ValueSingleObservable.Subscribe(new ActionObserver<NumberPadReading<float>>(x => singles.Add(x.Value)));
                    button.ValueChanged += (_, args) => raised.Add(args.Value);
                    var current = 0;
                    var changes = 0;
                    foreach (var value in values)
                    {
                        button.Value = value;
                        if (value != current && Math.Abs(value) <= Limit)
                        {
                            current = value;
                            changes++;
                        }

                        if (!DoubleComparison.AreClose(button.Value, current) || !DoubleComparison.AreClose(button.ValueSingle, current))
                        {
                            return false;
                        }
                    }

                    var captioned = changes == 0
                        || Equals(button.Content, string.Create(CultureInfo.CurrentCulture, $"{current}{(newLine ? "\r\n" : " ")}mm"));
                    return captioned && raised.Count == changes && published.Count == changes && singles.Count == changes;
                },
                iter: 30,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies a keypad asked for as soon as the button is set up stays open.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowKeypad_AsSoonAsTheButtonIsSetUp_KeepsTheKeypadOpen()
    {
        const int Seconds = 30;
        Drawn<bool, bool> seen = default;
        var button = new ProbeButton { Minimum = 0, Maximum = Range };
        button.BeginInit();
        button.EndInit();
        var earlier = Keypads();
        ((ICommand)button.ShowKeypad!).Execute(null);
        var asked = Stopwatch.GetTimestamp();
        while (NewKeypad(earlier) is null && Stopwatch.GetElapsedTime(asked) < TimeSpan.FromSeconds(Seconds))
        {
            await Dispatcher.Yield(DispatcherPriority.Background);
        }

        var opened = NewKeypad(earlier) is not null;
        seen = Drawn.Of(opened, await KeepsKeypad(button, earlier));
        button.Dispose();

        using (Assert.Multiple())
        {
            await Assert.That(seen.First).IsTrue();
            await Assert.That(seen.Second).IsTrue().Because("only disabling the button closes the keypad");
        }
    }

    /// <summary>Verifies the keypad command, the live limits and releasing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ShowKeypad_OpensAKeypadThatFollowsTheButton()
    {
        const int Seconds = 30;
        Drawn<bool, bool, double, double, bool> seen = default;

        // The command reports on ReactiveUI's main scheduler, which the application's set-up provides.
        var button = new ProbeButton { Minimum = 0, Maximum = Range, Units = "mm" };
        button.BeginInit();
        button.EndInit();
        var created = !button.InDesigner && button.ShowKeypad is not null;

        // Without a keypad there is nothing to pass the mask or the theme manager on to.
        button.MaskColor = System.Windows.Media.Brushes.Blue;
        button.UseCrissCrossThemeManager = true;
        var earlier = Keypads();
        ((ICommand)button.ShowKeypad!).Execute(null);

        // The command's subscriber opens the keypad, and may run after Execute returns.
        var asked = Stopwatch.GetTimestamp();
        while (NewKeypad(earlier) is null && Stopwatch.GetElapsedTime(asked) < TimeSpan.FromSeconds(Seconds))
        {
            await Dispatcher.Yield(DispatcherPriority.Background);
        }

        var keypad = NewKeypad(earlier);
        var opened = keypad is not null && !button.IsEnabled;
        button.Value = Range;
        button.Maximum = Limit;
        var lowered = button.Value;
        var keypadMaximum = keypad?.Value.Maximum ?? 0;
        button.Minimum = Limit;
        button.Units = "cm";
        button.DecimalPlaces = 1;
        button.MaskColor = System.Windows.Media.Brushes.Red;
        button.UseCrissCrossThemeManager = false;
        button.RaiseEvent(new(FrameworkElement.LoadedEvent));
        button.Command = ApplicationCommands.Close;
        button.RaiseEvent(new(FrameworkElement.LoadedEvent));
        button.IsEnabled = false;
        button.IsEnabled = true;
        button.DisposeKeypad();
        button.DisposeKeypad();
        button.Release(false);
        button.Dispose();
        var unchanged = ((NumericPushButton?)null).UpdateSpinButtonContent() is null;
        seen = Drawn.Of(created, opened, lowered, keypadMaximum, unchanged);

        using (Assert.Multiple())
        {
            await Assert.That(seen.First).IsTrue().Because("the button makes its command");
            await Assert.That(seen.Second).IsTrue().Because("the keypad disables the button as it opens");
            await Assert.That(seen.Third).IsEqualTo(Limit).Because("lowering the maximum lowers the value");
            await Assert.That(seen.Fourth).IsEqualTo(Limit).Because("the open keypad takes the new maximum");
            await Assert.That(seen.Fifth).IsTrue().Because("no button gives no content");
        }
    }

    /// <summary>Gets the keypad windows of the application.</summary>
    /// <returns>The keypads.</returns>
    private static HashSet<NumberPad> Keypads()
    {
        HashSet<NumberPad> keypads = [];
        foreach (var window in Application.Current.Windows)
        {
            if (window is NumberPad keypad)
            {
                _ = keypads.Add(keypad);
            }
        }

        return keypads;
    }

    /// <summary>Finds a keypad window that was not there before.</summary>
    /// <param name="earlier">The keypads that were there.</param>
    /// <returns>The keypad, or null.</returns>
    private static NumberPad? NewKeypad(HashSet<NumberPad> earlier)
    {
        foreach (var keypad in Keypads())
        {
            if (!earlier.Contains(keypad))
            {
                return keypad;
            }
        }

        return null;
    }

    /// <summary>Lets the queued work of the button run and any wait to close the keypad end, then looks for the keypad.</summary>
    /// <param name="button">The button.</param>
    /// <param name="earlier">The keypads that were open before the button opened its own.</param>
    /// <returns>True when nothing is left that could close the keypad, and the keypad is still open.</returns>
    private static async Task<bool> KeepsKeypad(NumericPushButton button, HashSet<NumberPad> earlier)
    {
        // Only the timer of the button closes a keypad later, so the keypad stays once that timer is not running.
        await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
        var asked = Stopwatch.GetTimestamp();
        while (button.IsClosingKeypad && Stopwatch.GetElapsedTime(asked) < TimeSpan.FromSeconds(KeypadSeconds))
        {
            await Dispatcher.Yield(DispatcherPriority.Background);
        }

        return !button.IsClosingKeypad && NewKeypad(earlier) is not null;
    }

    /// <summary>A button that lets the tests reach its protected members.</summary>
    [DebuggerDisplay("ProbeButton: {Value}")]
    private sealed class ProbeButton : NumericPushButton
    {
        /// <summary>Gets a value indicating whether a designer is running.</summary>
        internal bool InDesigner => InDesignMode;

        /// <summary>Releases the button.</summary>
        /// <param name="disposing">True to release managed resources.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Release(bool disposing) => Dispose(disposing);
    }
}
