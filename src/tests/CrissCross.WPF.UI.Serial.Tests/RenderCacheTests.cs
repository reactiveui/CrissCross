// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks that <see cref="RaisedBorder"/> and <see cref="Arc"/> keep what they draw until an input changes.</summary>
public sealed class RenderCacheTests
{
    /// <summary>The side of the controls.</summary>
    private const double Side = 60D;

    /// <summary>The end of the arc.</summary>
    private const double EndAngle = 90D;

    /// <summary>The content clip and padding are kept between renders and remade when the shape changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RaisedBorder_RemakesItsOutlinesOnlyForANewShape()
    {
        var border = new ProbeRaisedBorder { BorderThickness = new(1) };
        var size = new Size(Side, Side);
        border.Measure(size);
        border.Arrange(new(size));
        border.Draw();
        var part = (System.Windows.Controls.Border)border.Template.FindName("PART_MainBorder", border);
        var clip = part.Clip;
        border.Draw();
        var kept = ReferenceEquals(part.Clip, clip);
        var narrow = part.Padding;
        border.Padding = new(1);
        border.Draw();

        await Assert.That(kept && clip.IsFrozen && !ReferenceEquals(part.Clip, clip)).IsTrue();
        await Assert.That(part.Padding).IsNotEqualTo(narrow);
    }

    /// <summary>The path of an arc is kept until an angle changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Arc_RemakesItsPathOnlyForANewOutline()
    {
        var arc = new ProbeArc { StartAngle = 0, EndAngle = EndAngle, Stroke = Brushes.Red };
        var size = new Size(Side, Side);
        arc.Measure(size);
        arc.Arrange(new(size));
        var path = arc.Path;
        var kept = ReferenceEquals(arc.Path, path);
        var fresh = arc.Fresh();
        arc.EndAngle = EndAngle + EndAngle;

        await Assert.That(kept && path.IsFrozen).IsTrue();
        await Assert.That(!ReferenceEquals(arc.Path, path)).IsTrue();
        await Assert.That(!fresh.IsFrozen && !ReferenceEquals(fresh, path)).IsTrue();
    }

    /// <summary>A raised border that can be drawn on demand.</summary>
    private sealed class ProbeRaisedBorder : RaisedBorder
    {
        /// <summary>Draws the border.</summary>
        internal void Draw()
        {
            var visual = new DrawingVisual();
            using var context = visual.RenderOpen();
            OnRender(context);
        }
    }

    /// <summary>An arc that shows its path.</summary>
    private sealed class ProbeArc : Arc
    {
        /// <summary>Gets the path the shape draws.</summary>
        internal Geometry Path => DefiningGeometry;

        /// <summary>Makes a path for a derived class to use.</summary>
        /// <returns>The path.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Geometry Fresh() => DefinedGeometry();
    }
}
