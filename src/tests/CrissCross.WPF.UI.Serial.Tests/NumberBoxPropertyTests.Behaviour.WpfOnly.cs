// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using static CrissCross.Reactive.WPF.UI.Tests.NumberBoxPropertyTests;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using static CrissCross.WPF.UI.Tests.NumberBoxPropertyTests;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks stepping and validation of <c>NumberBox</c>.</summary>
public sealed partial class NumberBoxPropertyTests
{
    /// <summary>The largest magnitude of the range.</summary>
    private const int Range = 50;

    /// <summary>The small step.</summary>
    private const int Small = 3;

    /// <summary>Verifies buttons and keys step the value and keep it in range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Steps_StayInsideTheRange()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[0, 6].Array[1, 8].Sample(
                static steps =>
                {
                    var box = new ProbeNumberBox { Minimum = -Range, Maximum = Range, SmallChange = Small, LargeChange = Large, Value = 0 };
                    var model = 0D;
                    var raised = 0;
                    var expectedRaised = 0;
                    box.ValueChanged += (_, _) => raised++;
                    foreach (var step in steps)
                    {
                        var before = model;
                        var change = box.Take(step);
                        model = Math.Clamp(model + change, -Range, Range);
                        expectedRaised += DoubleComparison.AreClose(before, model) ? 0 : 1;
                        if (box.Value is not { } actual || !DoubleComparison.AreClose(actual, model)
                            || box.Text != model.ToString(CultureInfo.CurrentCulture))
                        {
                            return false;
                        }
                    }

                    return raised >= expectedRaised;
                },
                iter: 25,
                threads: 1);
            return true;
        }
    }

    /// <summary>
    /// Verifies typed text is applied on leaving, clamped, and replaced when it is not a number. The validation mode
    /// does not change this.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task LostFocus_ValidatesTheText() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeNumberBox { Minimum = -Range, Maximum = Range },
            Gen.Select(Gen.Int[-Range - Range, Range + Range], Gen.Enum<NumberBoxValidationMode>(), Drawn.Of),
            static (box, input) =>
            {
                var (typed, mode) = input;
                box.ValidationMode = mode;
                box.Value = 1;
                box.Text = typed.ToString(CultureInfo.CurrentCulture);
                box.Leave();
                var applied = box.Value is { } value && DoubleComparison.AreClose(value, Math.Clamp(typed, -Range, Range));
                var kept = box.Value;
                box.Text = "words";
                box.Leave();
                var ignored = Nullable.Equals(box.Value, kept) && box.Text == kept!.Value.ToString(CultureInfo.CurrentCulture);
                box.Text = "  ";
                box.Leave();
                return applied && ignored && box.Value is null;
            })).IsTrue();

    /// <summary>Verifies a value set by code is kept inside the range, the minimum winning over a smaller maximum.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Value_IsKeptInsideTheRange()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[-Range, Range], Gen.Int[-Range, Range], Gen.Int[-Range - Range, Range + Range], Drawn.Of).Sample(
                static (minimum, maximum, value) =>
                {
                    var box = new NumberBox { Minimum = minimum, Maximum = maximum, Value = value };
                    var expected = Math.Max(minimum, Math.Min(maximum, value));
                    return box.Value is { } actual && DoubleComparison.AreClose(actual, expected);
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies a count of decimal places that rounding refuses is limited instead of throwing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task MaxDecimalPlaces_OutsideWhatRoundingTakes_IsLimited() =>
        await Assert.That(await UiProperty.Sample(
            static () => new NumberBox(),
            Gen.Int[-100, 100],
            static (box, places) =>
            {
                box.Value = null;
                box.MaxDecimalPlaces = places;
                const double Halfway = 1.5D;
                const int MostPlaces = 15;
                box.Value = Halfway;
                var expected = Math.Round(Halfway, Math.Clamp(places, 0, MostPlaces));
                return box.Text == expected.ToString(CultureInfo.CurrentCulture);
            })).IsTrue();

    /// <summary>Verifies the clear button, read-only keys, pasting and templating.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OtherInput_IsHandled()
    {
        var box = new ProbeNumberBox { Value = 1 };
        box.Press("clear");
        var cleared = box.Text.Length == 0;
        box.IsReadOnly = true;
        box.Key(System.Windows.Input.Key.Up);
        var untouched = box.Text.Length == 0;
        box.Text = "4";
        box.Paste(box);
        box.Paste(Range);
        const int Pasted = 4;
        var pasted = box.Value is { } value && DoubleComparison.AreClose(value, Pasted);
        box.BeginInit();
        box.EndInit();
        var type = typeof(NumberBox);
        ControlTemplate first = new(type);
        ControlTemplate second = new(type);
        box.Template = first;
        box.Value = null;
        box.Text = "6";
        box.Template = second;
        await Assert.That(cleared && untouched && pasted && box.Text == "6").IsTrue();
    }

    /// <summary>A number box that lets the tests reach its protected members.</summary>
    [DebuggerDisplay("ProbeNumberBox: {Value}")]
    private sealed class ProbeNumberBox : NumberBox
    {
        /// <summary>Takes one of the step actions.</summary>
        /// <param name="step">The action.</param>
        /// <returns>The change the action asks for.</returns>
        internal double Take(int step)
        {
            switch (step)
            {
                case 0:
                    {
                        Press("increment");
                        return SmallChange;
                    }

                case 1:
                    {
                        Press("decrement");
                        return -SmallChange;
                    }

                case 1 + 1:
                    {
                        Key(System.Windows.Input.Key.Up);
                        return SmallChange;
                    }

                case 1 + 1 + 1:
                    {
                        Key(System.Windows.Input.Key.Down);
                        return -SmallChange;
                    }

                case 1 + 1 + 1 + 1:
                    {
                        Key(System.Windows.Input.Key.PageUp);
                        return LargeChange;
                    }

                case 1 + 1 + 1 + 1 + 1:
                    {
                        Key(System.Windows.Input.Key.PageDown);
                        return -LargeChange;
                    }

                default:
                    {
                        Key(System.Windows.Input.Key.Enter);
                        return 0;
                    }
            }
        }

        /// <summary>Presses a template button.</summary>
        /// <param name="parameter">The button.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Press(string parameter) => OnTemplateButtonClick(parameter);

        /// <summary>Releases a key.</summary>
        /// <param name="key">The key.</param>
        internal void Key(Key key)
        {
            using var source = new HwndSource(default);
            OnKeyUp(new(Keyboard.PrimaryDevice, source, 0, key) { RoutedEvent = Keyboard.KeyUpEvent });
        }

        /// <summary>Leaves the box.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Leave() => OnLostFocus(new(LostFocusEvent));

        /// <summary>Reports a paste.</summary>
        /// <param name="sender">The sender.</param>
        internal void Paste(object sender)
        {
            DataObject data = new("4");
            OnClipboardPaste(sender, new(data, false, DataFormats.Text));
        }
    }
}
