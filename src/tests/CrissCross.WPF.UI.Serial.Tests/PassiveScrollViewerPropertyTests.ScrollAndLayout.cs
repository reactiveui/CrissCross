// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

#if REACTIVE_SHIM
using CsCheck;
using Box = System.Windows.Controls.Border;
using Size = System.Windows.Size;
using Ui = CrissCross.Reactive.WPF.UI.Controls;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CsCheck;
using Box = System.Windows.Controls.Border;
using Size = System.Windows.Size;
using Ui = CrissCross.WPF.UI.Controls;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>PassiveScrollViewer</c>.</summary>
public sealed partial class PassiveScrollViewerPropertyTests
{
    /// <summary>The height of the scrolling viewport.</summary>
    internal const int Viewport = 100;

    /// <summary>The tallest content, in viewports.</summary>
    private const int TallestContent = 3;

    /// <summary>The furthest offset, in viewports.</summary>
    private const int FurthestOffset = 2;

    /// <summary>Verifies the wheel is handled only when the viewer can still scroll that way.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PassiveScrollViewer_PassesTheWheelOnAtTheEnds()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[0, TallestContent * Viewport], Gen.Int[0, FurthestOffset * Viewport], Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (height, offset, up, spill, disabled) =>
                {
                    var viewer = new ProbePassive
                    {
                        IsScrollSpillEnabled = spill,
                        VerticalScrollBarVisibility = disabled ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto,
                        Content = new Box { Height = height },
                    };
                    var window = new Window { Content = new Canvas { Children = { viewer } } };
                    viewer.Width = Viewport;
                    viewer.Height = Viewport;
                    try
                    {
                        window.Show();
                        viewer.ScrollToVerticalOffset(offset);
                        viewer.UpdateLayout();
                        var atEnd = up ? viewer.VerticalOffset == 0 : viewer.VerticalOffset >= viewer.ScrollableHeight;
                        var passes = disabled || viewer.ScrollableHeight <= 0 || (spill && atEnd);
                        var wheel = new MouseWheelEventArgs(Mouse.PrimaryDevice, 0, up ? 1 : -1) { RoutedEvent = UIElement.MouseWheelEvent };
                        viewer.Wheel(wheel);
                        return wheel.Handled != passes;
                    }
                    finally
                    {
                        window.Close();
                    }
                },
                iter: 30,
                threads: 1);
            return true;
        }
    }

    /// <summary>A passive viewer that accepts a wheel turn.</summary>
    [DebuggerDisplay("ProbePassive: {VerticalOffset}")]
    private sealed class ProbePassive : Ui.PassiveScrollViewer
    {
        /// <summary>Turns the wheel.</summary>
        /// <param name="e">The turn.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Wheel(MouseWheelEventArgs e) => OnMouseWheel(e);
    }
}
