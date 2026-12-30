// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using IViewFor = ReactiveUI.Binding.Reactive.IViewFor;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using IViewFor = ReactiveUI.Binding.IViewFor;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>TitleBarButton</c>.</summary>
public sealed partial class TitleBarButtonPropertyTests
{
    /// <summary>The largest number of requests made in one sample.</summary>
    internal const int MostRequests = 12;

    /// <summary>Verifies a caption button swaps its brushes while hovered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleBarButton_HoversAndClicks()
    {
        var buttons = 0;
        var clicks = 0;
        Gen.Bool.Array[0, MostRequests].Sample(
            hovers =>
            {
                var button = new TitleBarButton
                {
                    ButtonType = TitleBarButtonType.Close,
                    MouseOverBackground = Brushes.Red,
                    ButtonsForeground = Brushes.Black,
                    MouseOverButtonsForeground = Brushes.White,
                };
                button.Click += (_, _) => clicks++;
                var hovered = false;
                foreach (var hover in hovers)
                {
                    if (hover)
                    {
                        button.Hover();
                    }
                    else
                    {
                        button.RemoveHover();
                    }

                    hovered = hover;
                    if (button.IsHovered != hovered
                        || (hovered && !ReferenceEquals(button.RenderButtonsForeground, Brushes.White)))
                    {
                        return false;
                    }
                }

                button.InvokeClick();
                buttons++;
                return true;
            },
            iter: 30,
            threads: 1);
        await Dispatcher.Yield(DispatcherPriority.Background);
        await Assert.That(clicks == buttons).IsTrue();
    }
}
