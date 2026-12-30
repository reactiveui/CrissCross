// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using NativeBorder = Microsoft.UI.Xaml.Controls.Border;
using NativeButton = Microsoft.UI.Xaml.Controls.Button;
using NativeControl = Microsoft.UI.Xaml.Controls.Control;
using NativePanel = Microsoft.UI.Xaml.Controls.StackPanel;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Compares the layered buttons with a plain model of their settings and their focus outline.</summary>
internal static class LayeredChecks
{
    /// <summary>The samples of the settings. Building controls is slow, so this is below the default.</summary>
    private const int Iterations = 25;

    /// <summary>The number of outlines that one button is focused with.</summary>
    private const int Outlines = 6;

    /// <summary>The widest edge of a generated outline.</summary>
    private const int WidestEdge = 6;

    /// <summary>How much thinner the focus outline is than the hover outline.</summary>
    private const double Inset = 2D;

    /// <summary>A second outline that is wider than the inset.</summary>
    private const double Wide = 3D;

    /// <summary>The name of the border that draws the outline.</summary>
    private const string Indicator = "PART_UserHintBorder";

    /// <summary>A brush, a new one for each sample.</summary>
    private static readonly Gen<Brush> Paint = Gen.Const(static () => (Brush)new SolidColorBrush(Microsoft.UI.Colors.Teal));

    /// <summary>An outline with four edges of their own, often at or below the inset of the focus outline.</summary>
    private static readonly Gen<Thickness> Outline = Gen.Select(
        Gen.Int[0, WidestEdge],
        Gen.Int[0, WidestEdge],
        Gen.Int[0, WidestEdge],
        Gen.Int[0, WidestEdge],
        static (left, top, right, bottom) => new Thickness(left, top, right, bottom));

    /// <summary>Checks the settings that every layered button has are read back through the contract and the property.</summary>
    /// <param name="create">Creates a button.</param>
    /// <param name="properties">The properties in the order of the contract.</param>
    /// <returns>True when every setting is read back.</returns>
    internal static Task<bool> KeepsTheSettings(Func<ILayeredButton> create, LayeredProperties properties)
    {
        Gen.Select(Outline, Outline, Outline, Paint, Gen.Int[0, WidestEdge], Drawn.Of)
            .Sample(
                (outline, minor, corner, paint, radius) =>
                {
                    var button = create();
                    var owner = (DependencyObject)button;
                    var first = new CornerRadius(radius);
                    var second = new CornerRadius(corner.Left, corner.Top, corner.Right, corner.Bottom);
                    button.CornerRadius1 = first;
                    button.CornerRadius2 = second;
                    button.FocusBorderThickness = outline;
                    button.FocusBrush = paint;
                    button.GlareBrush = paint;
                    button.MinorBorderBrush1 = paint;
                    button.MinorBorderThickness1 = minor;
                    return Equals(owner.GetValue(properties.CornerRadius1), first)
                        && Equals(owner.GetValue(properties.CornerRadius2), second)
                        && Equals(owner.GetValue(properties.FocusBorderThickness), outline)
                        && ReferenceEquals(owner.GetValue(properties.FocusBrush), paint)
                        && ReferenceEquals(owner.GetValue(properties.GlareBrush), paint)
                        && ReferenceEquals(owner.GetValue(properties.MinorBorderBrush1), paint)
                        && Equals(owner.GetValue(properties.MinorBorderThickness1), minor)
                        && button.CornerRadius1 == first
                        && button.CornerRadius2 == second
                        && button.FocusBorderThickness == outline
                        && ReferenceEquals(button.FocusBrush, paint)
                        && ReferenceEquals(button.GlareBrush, paint)
                        && ReferenceEquals(button.MinorBorderBrush1, paint)
                        && button.MinorBorderThickness1 == minor;
                },
                iter: Iterations,
                threads: 1);
        return Task.FromResult(true);
    }

    /// <summary>Shows a button, moves the focus to it and away, and compares the outline with the model each time.</summary>
    /// <typeparam name="TButton">The button type.</typeparam>
    /// <param name="create">Creates a button that has the outline part in its template.</param>
    /// <param name="insetsTheOutline">Whether a focused outline of one unit is moved inwards.</param>
    /// <returns>Empty when the outline always agrees, or the first difference.</returns>
    internal static async Task<string> FollowsTheFocus<TButton>(Func<TButton> create, bool insetsTheOutline)
        where TButton : NativeControl, ILayeredButton
    {
        List<Thickness> outlines = [new(Inset), new(Wide)];
        for (var index = 0; index < Outlines; index++)
        {
            outlines.Add(Outline.Single());
        }

        var failed = string.Empty;
        var button = create();
        var other = new NativeButton { Content = "other" };
        var panel = new NativePanel();
        panel.Children.Add(other);
        panel.Children.Add(button);
        await TestWindow.Show(panel, async () =>
        {
            if (TestWindow.Find<NativeBorder>(button, Indicator) is not { } indicator)
            {
                failed = "no outline part";
                return;
            }

            foreach (var outline in outlines)
            {
                _ = other.Focus(FocusState.Programmatic);
                button.FocusBorderThickness = outline;
                if (!await TestWindow.WaitUntil(() => indicator.BorderThickness == default && indicator.Margin == default))
                {
                    failed = $"unfocused {outline}: {indicator.BorderThickness}, margin {indicator.Margin}";
                    return;
                }

                _ = button.Focus(FocusState.Programmatic);
                var expected = Focused(outline);
                Thickness margin = insetsTheOutline && DoubleComparison.AreClose(expected.Left, 1D) ? new(1D) : default;
                if (await TestWindow.WaitUntil(() => indicator.BorderThickness == expected && indicator.Margin == margin))
                {
                    continue;
                }

                failed = $"focused {outline}: {indicator.BorderThickness}, margin {indicator.Margin}, expected {expected}, {margin}";
                return;
            }
        });
        return failed;
    }

    /// <summary>The model of the outline of a focused button: two units thinner, and one unit where that leaves nothing.</summary>
    /// <param name="outline">The outline of a button under the pointer.</param>
    /// <returns>The focused outline.</returns>
    private static Thickness Focused(Thickness outline)
    {
        return new(Edge(outline.Left), Edge(outline.Top), Edge(outline.Right), Edge(outline.Bottom));

        static double Edge(double edge) => edge <= Inset ? 1D : edge - Inset;
    }
}
