// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;
using Border = CrissCross.Reactive.WinUI.UI.Controls.Border;
using Box = Microsoft.UI.Xaml.Controls.Border;
using FontIcon = CrissCross.Reactive.WinUI.UI.Controls.FontIcon;
using Size = Windows.Foundation.Size;
using Ui = CrissCross.Reactive.WinUI.UI.Controls;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;
using Border = CrissCross.WinUI.UI.Controls.Border;
using Box = Microsoft.UI.Xaml.Controls.Border;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;
using Size = Windows.Foundation.Size;
using Ui = CrissCross.WinUI.UI.Controls;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using Box = System.Windows.Controls.Border;
using Size = System.Windows.Size;
using Ui = CrissCross.Reactive.WPF.UI.Controls;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using Box = System.Windows.Controls.Border;
using Size = System.Windows.Size;
using Ui = CrissCross.WPF.UI.Controls;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>Arc</c>.</summary>
public sealed partial class ArcPropertyTests
{
    /// <summary>The height of the scrolling viewport.</summary>
    internal const int Viewport = 100;

    /// <summary>Verifies the arc and the icons take exactly the space they are arranged in.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ArcAndIcons_TakeTheArrangedSpace()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, Viewport], Gen.Int[1, Viewport], Drawn.Of).Sample(
                static (width, height) =>
                {
                    var size = new Size(width, height);
                    var arc = new ProbeArcForScrollAndLayout();
                    var icon = new ProbeIcon();
                    var arcDesired = arc.Desire(size);
                    var iconDesired = icon.Desire(size);
                    return arcDesired.Width <= width && iconDesired.Width >= 0
                        && arc.Place(size) == size && icon.Place(size) == size;
                },
                iter: 20,
                threads: 1);
            return true;
        }
    }

    /// <summary>An arc whose layout members can be called.</summary>
    [DebuggerDisplay("ProbeArc: {StartAngle}")]
    private sealed class ProbeArcForScrollAndLayout : Ui.Arc
    {
        /// <summary>Measures the element.</summary>
        /// <param name="size">The offered size.</param>
        /// <returns>The desired size.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Size Desire(Size size) => MeasureOverride(size);

        /// <summary>Arranges the element.</summary>
        /// <param name="size">The final size.</param>
        /// <returns>The used size.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Size Place(Size size) => ArrangeOverride(size);
    }

    /// <summary>An icon whose layout members can be called.</summary>
    [DebuggerDisplay("ProbeIcon")]
    private sealed class ProbeIcon : Ui.FontIcon
    {
        /// <summary>Measures the element.</summary>
        /// <param name="size">The offered size.</param>
        /// <returns>The desired size.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Size Desire(Size size) => MeasureOverride(size);

        /// <summary>Arranges the element.</summary>
        /// <param name="size">The final size.</param>
        /// <returns>The used size.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Size Place(Size size) => ArrangeOverride(size);
    }
}
