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

/// <summary>Checks <c>GridViewHeaderDrag</c>.</summary>
public sealed class GridViewHeaderDragTests
{
    /// <summary>A header floats while dragged, follows the drag, and gives its column when put down.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LiftSlideAndPutDown_MoveAHeader()
    {
        const double Distance = 12;
        var column = new GridViewColumn();
        var header = new GridViewColumnHeader { Column = column };
        var idle = !GridViewHeaderDrag.Slide(header, Distance) && GridViewHeaderDrag.PutDown(header) is null && !GridViewHeaderDrag.Lift(new());
        var lifted = GridViewHeaderDrag.Lift(header)
            && header.Role == GridViewColumnHeaderRole.Floating
            && GridViewHeaderDrag.Slide(header, Distance)
            && header.RenderTransform is TranslateTransform { X: Distance };
        var put = ReferenceEquals(GridViewHeaderDrag.PutDown(header), column) && header.Role == GridViewColumnHeaderRole.Normal && header.RenderTransform is not TranslateTransform;
        GridViewHeaderDrag.MoveColumn(null, column, 0);
        await Assert.That((idle && lifted && put)).IsTrue();
    }
}
