// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Animations;
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;
using CrissCross.Reactive.WinUI.UI.Hardware;
using CrissCross.Reactive.WinUI.UI.Markup;
using CrissCross.Reactive.WinUI.UI.Storage;
using CrissCross.Reactive.WinUI.UI.TaskBar;
using Border = Microsoft.UI.Xaml.Controls.Border;
using FontIcon = Microsoft.UI.Xaml.Controls.FontIcon;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Image = Microsoft.UI.Xaml.Controls.Image;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Animations;
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.BBCode;
using CrissCross.WinUI.UI.Hardware;
using CrissCross.WinUI.UI.Markup;
using CrissCross.WinUI.UI.Storage;
using CrissCross.WinUI.UI.TaskBar;
using Border = Microsoft.UI.Xaml.Controls.Border;
using FontIcon = Microsoft.UI.Xaml.Controls.FontIcon;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Image = Microsoft.UI.Xaml.Controls.Image;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>EntranceStoryboard</c>.</summary>
public sealed class EntranceStoryboardTests
{
    /// <summary>A slide adds a transform, and keeps one the element already has.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Begin_WithAnOffset_SlidesATransform()
    {
        var fresh = new Border();
        EntranceStoryboard.Begin(fresh, 1, 0, false, TimeSpan.Zero, new CubicEase());
        var kept = new TranslateTransform();
        var moved = new Border { RenderTransform = kept };
        EntranceStoryboard.Begin(moved, 0, 1, true, TimeSpan.Zero, new CubicEase());
        var still = new Border();
        EntranceStoryboard.Begin(still, 0, 0, true, TimeSpan.Zero, new CubicEase());
        await Assert.That((fresh.RenderTransform is TranslateTransform && ReferenceEquals(moved.RenderTransform, kept) && still.RenderTransform is not TranslateTransform)).IsTrue();
    }
}
