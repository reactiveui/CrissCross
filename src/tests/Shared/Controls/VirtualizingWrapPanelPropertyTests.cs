// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Windows.Foundation;
using ListBoxItem = Microsoft.UI.Xaml.Controls.ListBoxItem;
using Orientation = Microsoft.UI.Xaml.Controls.Orientation;
using Point = Windows.Foundation.Point;
using Size = Windows.Foundation.Size;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Windows.Foundation;
using ListBoxItem = Microsoft.UI.Xaml.Controls.ListBoxItem;
using Orientation = Microsoft.UI.Xaml.Controls.Orientation;
using Point = Windows.Foundation.Point;
using Size = Windows.Foundation.Size;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using CrissCross.Reactive.WPF.UI.Controls;
using ListBoxItem = System.Windows.Controls.ListBoxItem;
using Orientation = System.Windows.Controls.Orientation;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using CrissCross.WPF.UI.Controls;
using ListBoxItem = System.Windows.Controls.ListBoxItem;
using Orientation = System.Windows.Controls.Orientation;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the wrap panel's layout against a model of rows and columns.</summary>
public sealed partial class VirtualizingWrapPanelPropertyTests
{
    /// <summary>Verifies the spacing mode keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SpacingMode_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new VirtualizingWrapPanel(),
            VirtualizingWrapPanel.SpacingModeProperty,
            Gen.Enum<SpacingMode>(),
            static (panel, value) => panel.SpacingMode = value,
            static panel => panel.SpacingMode)).IsTrue();

    /// <summary>Verifies the orientation keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Orientation_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new VirtualizingWrapPanel(),
            VirtualizingWrapPanel.OrientationProperty,
            Gen.Enum<Orientation>(),
            static (panel, value) => panel.Orientation = value,
            static panel => panel.Orientation)).IsTrue();

    /// <summary>Verifies the item size keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemSize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new VirtualizingWrapPanel(),
            VirtualizingWrapPanel.ItemSizeProperty,
            Gen.Select(UiValues.Number, UiValues.Number, static (width, height) => new Size(width, height)),
            static (panel, value) => panel.ItemSize = value,
            static panel => panel.ItemSize)).IsTrue();

    /// <summary>Verifies the stretch flag keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StretchItems_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new VirtualizingWrapPanel(),
            VirtualizingWrapPanel.StretchItemsProperty,
            Gen.Bool,
            static (panel, value) => panel.StretchItems = value,
            static panel => panel.StretchItems)).IsTrue();

    /// <summary>Keeps an offset inside the content.</summary>
    /// <param name="offset">The offset.</param>
    /// <param name="view">The visible length.</param>
    /// <param name="extent">The content length.</param>
    /// <returns>The offset inside the content.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double Within(double offset, double view, double extent) => Math.Max(0, Math.Min(offset, extent - view));
}
