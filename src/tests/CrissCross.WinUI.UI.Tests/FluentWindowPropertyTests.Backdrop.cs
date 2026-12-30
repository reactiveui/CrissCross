// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;
using FluentWindow = CrissCross.Reactive.WinUI.UI.Controls.FluentWindow;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using FluentWindow = CrissCross.WinUI.UI.Controls.FluentWindow;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the material, the title and the message owner of a <c>FluentWindow</c>.</summary>
public sealed partial class FluentWindowPropertyTests
{
    /// <summary>The background goes only when the material can be drawn in its place.</summary>
    /// <param name="isSupported">Whether Windows can draw the material.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task ShowBackdrop_RemovesTheBackgroundOnlyWhenSupported(bool isSupported)
    {
        var grid = new Microsoft.UI.Xaml.Controls.Grid { Background = new SolidColorBrush(Microsoft.UI.Colors.Red) };
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window { Content = grid });

        FluentWindows.ShowBackdrop(window, WindowBackdropType.Mica, isSupported);

        await Assert.That(grid.Background is null).IsEqualTo(isSupported);
        await Assert.That(window.SystemBackdrop is not null).IsEqualTo(isSupported);
    }

    /// <summary>A window without content has no background to remove, so no material is applied.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowBackdrop_WithoutContent_AppliesNothing()
    {
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());

        FluentWindows.ShowBackdrop(window, WindowBackdropType.Mica, true);

        await Assert.That(window.SystemBackdrop).IsNull();
    }

    /// <summary>A missing title shows as an empty one, and messages find the window by its name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_NullAndTheMessageOwner_FollowTheWindow()
    {
        var window = OpenedWindows.Track(new FluentWindow { Name = "fluent-owner", Title = "Before" });

        window.Title = null!;

        await Assert.That(window.Chrome.Title).IsEqualTo(string.Empty);
        await Assert.That(((ICanShowMessages)window).Owner).IsEqualTo("fluent-owner");
    }
}
