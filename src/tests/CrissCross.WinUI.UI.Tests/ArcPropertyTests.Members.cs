// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
#if REACTIVE_SHIM
using Arc = CrissCross.Reactive.WinUI.UI.Controls.Arc;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Arc = CrissCross.WinUI.UI.Controls.Arc;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>Arc</c>.</summary>
public sealed partial class ArcPropertyTests
{
    /// <summary>The width and height of the arc.</summary>
    private const double Side = 100D;

    /// <summary>The degrees of half a turn.</summary>
    private const int HalfTurn = 180;

    /// <summary>A change of an angle decides whether the arc is the larger one and keeps its points on the circle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PropertyChangedCallbackAndIsLargeArcAndPointAtAngle_FollowTheAngles() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Select(Gen.Int[0, 359], Gen.Int[0, 359], Drawn.Of),
            static (panel, angles) =>
            {
                // The radii come from the size on screen, so the arc has to be laid out.
                var arc = new ProbeArc { Width = Side, Height = Side, StrokeThickness = 0D, SweepDirection = SweepDirection.Clockwise };
                panel.Children.Add(arc);
                panel.UpdateLayout();
                var (start, end) = angles;
                arc.StartAngle = start;
                arc.EndAngle = end;
                arc.Changed();
                var centre = arc.At(start);
                var opposite = arc.At(start + HalfTurn);
                var diameter = double.Hypot(centre.X - opposite.X, centre.Y - opposite.Y);
                return arc.IsLargeArc == Math.Abs(end - start) > HalfTurn && Math.Abs(diameter - Side) < 1D;
            })).IsTrue();

    /// <summary>Exposes the protected members.</summary>
    private sealed class ProbeArc : Arc
    {
        /// <summary>Gets the point of the arc at an angle.</summary>
        /// <param name="angle">The angle in degrees.</param>
        /// <returns>The point.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal Point At(double angle) => PointAtAngle(angle);

        /// <summary>Reports a change of an angle.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Changed() => PropertyChangedCallback(this, null!);
    }
}
