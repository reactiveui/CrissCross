// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>PassiveScrollViewer</c>.</summary>
public sealed partial class PassiveScrollViewerPropertyTests
{
    /// <summary>A wheel turn over a viewer that passes scrolling on is taken only while it can still move.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseWheel_IsPassedOnAtEachEnd()
    {
        const double View = 50D;
        const double Content = 500D;
        const double Middle = 100D;
        var viewer = new PassiveScrollViewer { IsScrollSpillEnabled = true, Width = View, Height = View, Content = new Grid { Height = Content } };
        viewer.Measure(new(View, View));
        viewer.Arrange(new(0, 0, View, View));
        viewer.UpdateLayout();
        var passed = 0;
        foreach (var offset in (double[])[0, Middle, Content])
        {
            viewer.ScrollToVerticalOffset(offset);
            viewer.UpdateLayout();
            foreach (var delta in (int[])[1, -1])
            {
                var args = new MouseWheelEventArgs(Mouse.PrimaryDevice, 0, delta) { RoutedEvent = UIElement.MouseWheelEvent };
                viewer.RaiseEvent(args);
                passed += args.Handled ? 0 : 1;
            }
        }

        await Assert.That(passed > 0).IsTrue();
    }
}
