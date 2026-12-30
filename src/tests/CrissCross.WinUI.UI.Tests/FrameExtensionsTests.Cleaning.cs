// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Extensions;
using Button = Microsoft.UI.Xaml.Controls.Button;
using InfoBar = CrissCross.Reactive.WinUI.UI.Controls.InfoBar;
using NumberBox = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;
using PersonPicture = CrissCross.Reactive.WinUI.UI.Controls.PersonPicture;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Extensions;
using Button = Microsoft.UI.Xaml.Controls.Button;
using InfoBar = CrissCross.WinUI.UI.Controls.InfoBar;
using NumberBox = CrissCross.WinUI.UI.Controls.NumberBox;
using PersonPicture = CrissCross.WinUI.UI.Controls.PersonPicture;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>FrameExtensions</c>.</summary>
public sealed partial class FrameExtensionsTests
{
    /// <summary>Clearing the history of a frame keeps the page it shows.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task CleanNavigation_KeepsTheCurrentPage()
    {
        var shown = string.Empty;
        var frame = new Microsoft.UI.Xaml.Controls.Frame();
        _ = frame.Navigate(typeof(Microsoft.UI.Xaml.Controls.Page));
        _ = frame.Navigate(typeof(Microsoft.UI.Xaml.Controls.Page));
        var page = frame.Content;
        var before = frame.BackStackDepth;
        FrameExtensions.CleanNavigation(frame);
        shown = $"{before} {frame.BackStackDepth} {ReferenceEquals(page, frame.Content)}";

        await Assert.That(shown).IsEqualTo("1 0 True");
    }
}
