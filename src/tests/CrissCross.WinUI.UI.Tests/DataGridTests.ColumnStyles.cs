// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CommunityToolkit.WinUI.UI.Controls;
using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using DataGrid = CrissCross.Reactive.WinUI.UI.Controls.DataGrid;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using DataGrid = CrissCross.WinUI.UI.Controls.DataGrid;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks which check box columns of a <c>DataGrid</c> take its shared styles.</summary>
public sealed partial class DataGridTests
{
    /// <summary>A new check box column takes the shared styles and follows their changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColumnsAdded_TakeAndFollowTheSharedStyles()
    {
        var first = new Style(typeof(Microsoft.UI.Xaml.Controls.CheckBox));
        var editing = new Style(typeof(Microsoft.UI.Xaml.Controls.CheckBox));
        var second = new Style(typeof(Microsoft.UI.Xaml.Controls.CheckBox));
        var grid = new DataGrid { CheckBoxColumnElementStyle = first, CheckBoxColumnEditingElementStyle = editing };
        var check = new DataGridCheckBoxColumn();
        var text = new DataGridTextColumn();
        var textStyle = text.ElementStyle;

        grid.Columns.Add(text);
        grid.Columns.Add(check);
        var taken = check.ElementStyle;
        var takenEditing = check.EditingElementStyle;
        grid.CheckBoxColumnElementStyle = second;

        await Assert.That(taken).IsSameReferenceAs(first);
        await Assert.That(takenEditing).IsSameReferenceAs(editing);
        await Assert.That(check.ElementStyle).IsSameReferenceAs(second);
        await Assert.That(text.ElementStyle).IsSameReferenceAs(textStyle);
    }

    /// <summary>A column with a style of its own keeps it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColumnsAdded_WithTheirOwnStyle_KeepIt()
    {
        var own = new Style(typeof(Microsoft.UI.Xaml.Controls.CheckBox));
        var grid = new DataGrid { CheckBoxColumnElementStyle = new(typeof(Microsoft.UI.Xaml.Controls.CheckBox)) };
        var check = new DataGridCheckBoxColumn { ElementStyle = own };

        grid.Columns.Add(check);

        await Assert.That(check.ElementStyle).IsSameReferenceAs(own);
    }
}
