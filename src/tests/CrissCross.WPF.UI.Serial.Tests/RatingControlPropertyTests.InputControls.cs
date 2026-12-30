// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using PasswordBox = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.PasswordBox;
using StackPanel = System.Windows.Controls.StackPanel;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>RatingControl</c>.</summary>
public sealed partial class RatingControlPropertyTests
{
    /// <summary>The number of stars.</summary>
    private const int StarsForInputControls = 5;

    /// <summary>The number of rating units in a star.</summary>
    private const int UnitsPerStar = 2;

    /// <summary>The percentage of the scale one unit covers.</summary>
    private const int PercentPerUnit = 10;

    /// <summary>The percentage one rating point covers.</summary>
    private const int PercentPerPoint = 20;

    /// <summary>The percentage added before an offset is rounded down.</summary>
    private const int Tolerance = 8;

    /// <summary>Verifies the value stays between zero and five and keys step it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RatingControl_ClampsAndSteps()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[-10, 20], Gen.Bool, Gen.Int[0, 3].Array[0, 12], Drawn.Of).Sample(
                static (start, half, keys) =>
                {
                    var rating = new ProbeRating { HalfStarEnabled = half };
                    var stars = rating.Templated();
                    const double halfStar = 1D / UnitsPerStar;
                    rating.Value = start * halfStar;
                    var model = Math.Clamp(start * halfStar, 0, StarsForInputControls);
                    var step = half ? halfStar : 1D;
                    foreach (var key in keys)
                    {
                        Key[] pressed = [Key.Right, Key.Up, Key.Left, Key.Down];
                        rating.Release(pressed[key]);
                        model = Math.Clamp(model + (key < 1 + 1 ? step : -step), 0, StarsForInputControls);
                    }

                    if (!DoubleComparison.AreClose(rating.Value, model))
                    {
                        return false;
                    }

                    rating.Move();
                    rating.Press();
                    rating.Leave();
                    var units = (int)((model * PercentPerPoint) + Tolerance) / PercentPerUnit;
                    var shownUnits = half || int.IsEvenInteger(units) ? units : units + 1;
                    if (!half && units < UnitsPerStar)
                    {
                        shownUnits = 0;
                    }

                    for (var i = 0; i < stars.Length; i++)
                    {
                        if (stars[i].Filled != shownUnits >= (i + 1) * UnitsPerStar)
                        {
                            return false;
                        }
                    }

                    return true;
                },
                iter: 25,
                threads: 1);
            return true;
        }
    }

    /// <summary>A key that is not an arrow leaves the rating as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnKeyUp_WithAnotherKey_LeavesTheRating()
    {
        const double Start = 2D;
        var rating = new ProbeRating { Value = Start };
        rating.Release(Key.A);
        await Assert.That(DoubleComparison.AreClose(rating.Value, Start)).IsTrue();
    }

    /// <summary>A rating control that lets the tests reach its input handlers.</summary>
    [DebuggerDisplay("ProbeRating: {Value}")]
    private sealed class ProbeRating : RatingControl
    {
        /// <summary>Applies a template with five stars.</summary>
        /// <returns>The stars.</returns>
        internal SymbolIcon[] Templated()
        {
            var root = new FrameworkElementFactory(typeof(StackPanel));
            for (var i = 1; i <= StarsForInputControls; i++)
            {
                root.AppendChild(new(typeof(SymbolIcon)) { Name = $"PART_Star{i}" });
            }

            Template = new(typeof(RatingControl)) { VisualTree = root };
            _ = ApplyTemplate();
            OnApplyTemplate();
            var stars = new SymbolIcon[StarsForInputControls];
            for (var i = 0; i < StarsForInputControls; i++)
            {
                stars[i] = (SymbolIcon)GetTemplateChild($"PART_Star{i + 1}");
            }

            return stars;
        }

        /// <summary>Releases a key.</summary>
        /// <param name="key">The key.</param>
        internal void Release(Key key)
        {
            using var source = new HwndSource(default);
            OnKeyUp(new(Keyboard.PrimaryDevice, source, 0, key) { RoutedEvent = Keyboard.KeyUpEvent });
        }

        /// <summary>Moves the mouse over the control.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Move() => OnMouseMove(new(Mouse.PrimaryDevice, 0) { RoutedEvent = MouseMoveEvent });

        /// <summary>Presses a button that is not the left one.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Press() => OnMouseDown(new(Mouse.PrimaryDevice, 0, MouseButton.Right) { RoutedEvent = MouseDownEvent });

        /// <summary>Moves the mouse away.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Leave() => OnMouseLeave(new(Mouse.PrimaryDevice, 0) { RoutedEvent = MouseLeaveEvent });
    }
}
