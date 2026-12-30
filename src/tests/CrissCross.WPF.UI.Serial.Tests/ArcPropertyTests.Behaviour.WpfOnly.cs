// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the geometry of <c>Arc</c>.</summary>
public sealed class ArcPropertyTests
{
    /// <summary>Degrees in a full circle.</summary>
    private const int Circle = 360;

    /// <summary>Degrees in a half circle.</summary>
    private const int HalfCircle = 180;

    /// <summary>Degrees in a right angle.</summary>
    private const int RightAngle = 90;

    /// <summary>Verifies a point lies on the ellipse, measured from the top in the sweep direction.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointAtAngle_LiesOnTheEllipse()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[-Circle, Circle], Gen.Int[20, 200], Gen.Int[20, 200], Gen.Int[1, 8], Gen.Bool, Drawn.Of).Sample(
                static (angle, width, height, stroke, clockwise) =>
                {
                    var direction = clockwise ? SweepDirection.Clockwise : SweepDirection.Counterclockwise;
                    var arc = new ProbeArc { StrokeThickness = stroke, SweepDirection = direction };
                    arc.Measure(new(width, height));
                    arc.Arrange(new(0, 0, width, height));
                    const double Half = 2D;
                    var radiusX = (arc.RenderSize.Width - stroke) / Half;
                    var radiusY = (arc.RenderSize.Height - stroke) / Half;
                    var turned = clockwise ? angle - RightAngle : angle + RightAngle;
                    var radians = turned * (Math.PI / HalfCircle);
                    var vertical = clockwise ? Math.Sin(radians) : -Math.Sin(radians);
                    var point = arc.At(angle);
                    return DoubleComparison.AreClose(point.X, radiusX + (radiusX * Math.Cos(radians)))
                        && DoubleComparison.AreClose(point.Y, radiusY + (radiusY * vertical));
                },
                iter: 60,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies an arc longer than a half circle is marked large and every part renders.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Angles_DecideALargeArc() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeArc { Stroke = Brushes.Red },
            Gen.Select(Gen.Int[-Circle, Circle], Gen.Int[-Circle, Circle], Drawn.Of<int, int>),
            static (arc, angles) =>
            {
                arc.StartAngle = angles.First;
                arc.EndAngle = angles.Second;
                const int Side = 100;
                var size = new Size(Side, Side);
                arc.Measure(size);
                arc.Arrange(new(size));
                var drawing = new DrawingGroup();
                using (var context = drawing.Open())
                {
                    arc.Render(context);
                }

                return arc.IsLargeArc == (Math.Abs(angles.Second - angles.First) > HalfCircle)
                    && !arc.Defined().IsEmpty() && !arc.Defining.IsEmpty()
                    && arc.Child(0) is System.Windows.Controls.Viewbox;
            })).IsTrue();

    /// <summary>Verifies only the first child exists and the change handler ignores other objects.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetVisualChild_RejectsOtherIndexes()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var arc = new ProbeArc();
            ProbeArc.Changed(new System.Windows.Controls.Border());
            try
            {
                _ = arc.Child(1);
                return false;
            }
            catch (ArgumentOutOfRangeException)
            {
                return true;
            }
        }
    }

    /// <summary>An arc that lets the tests reach its protected members.</summary>
    [DebuggerDisplay("ProbeArc: {StartAngle}")]
    private sealed class ProbeArc : Arc
    {
        /// <summary>Gets the geometry the shape reports.</summary>
        internal Geometry Defining => DefiningGeometry;

        /// <summary>Runs the change handler on another object.</summary>
        /// <param name="target">The object.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void Changed(DependencyObject target) =>
            PropertyChangedCallback(target, new(StartAngleProperty, 0D, 1D));

        /// <summary>Gets the point at an angle.</summary>
        /// <param name="angle">The angle.</param>
        /// <returns>The point.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Point At(double angle) => PointAtAngle(angle);

        /// <summary>Gets the geometry.</summary>
        /// <returns>The geometry.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Geometry Defined() => DefinedGeometry();

        /// <summary>Gets a visual child.</summary>
        /// <param name="index">The index.</param>
        /// <returns>The child.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Visual? Child(int index) => GetVisualChild(index);

        /// <summary>Renders the arc.</summary>
        /// <param name="context">The drawing context.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Render(DrawingContext context) => OnRender(context);
    }
}
