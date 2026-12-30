// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the ends of the line of an <c>Arc</c> and the callback that derived arcs use.</summary>
public sealed partial class ArcPropertyTests
{
    /// <summary>The end of the line takes the shape that the start is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StrokeStartLineCap_Changed_ShapesBothEnds()
    {
        var arc = new Arc { StrokeStartLineCap = PenLineCap.Square };

        await Assert.That(arc.StrokeEndLineCap).IsEqualTo(PenLineCap.Square);
    }

    /// <summary>The change callback of a derived arc updates an arc and leaves any other object alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PropertyChangedCallback_ForAnotherObject_ChangesNothing()
    {
        const double MoreThanHalf = 270D;
        var arc = new CallbackArc { StartAngle = 0D, EndAngle = MoreThanHalf };
        var other = new Microsoft.UI.Xaml.Controls.Border { Width = 1D };

        CallbackArc.Report(arc);
        CallbackArc.Report(other);

        await Assert.That($"{arc.IsLargeArc} {other.Width}").IsEqualTo("True 1");
    }

    /// <summary>Reaches the change callback.</summary>
    private sealed class CallbackArc : Arc
    {
        /// <summary>Reports a change on an object.</summary>
        /// <param name="owner">The object.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void Report(DependencyObject owner) => PropertyChangedCallback(owner, null!);
    }
}
