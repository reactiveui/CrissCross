// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
using CrissCross.Reactive.WPF.UI.Extensions;
using CrissCross.Reactive.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.BBCode;
using CrissCross.WPF.UI.Extensions;
using CrissCross.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>VirtualizingLayout</c>.</summary>
public sealed class VirtualizingLayoutTests
{
    /// <summary>The offset stays inside the content.</summary>
    /// <param name="offset">The offset asked for.</param>
    /// <param name="viewport">The length in view.</param>
    /// <param name="extent">The length of the content.</param>
    /// <param name="expected">The offset used.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(90D, 50D, 100D, 50D)]
    [Arguments(-1D, 50D, 100D, 0D)]
    public async Task ClampOffset_StaysInTheContent(double offset, double viewport, double extent, double expected) =>
        await Assert.That(VirtualizingLayout.ClampOffset(offset, viewport, extent)).IsEqualTo(expected);

    /// <summary>A row too narrow for one item still holds one.</summary>
    /// <param name="itemWidth">The width of an item.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(10D)]
    public async Task ItemsPerRow_HoldsAtLeastOne(double itemWidth) =>
        await Assert.That(VirtualizingLayout.ItemsPerRow(itemWidth - 1, itemWidth, 1)).IsEqualTo(1);
}
