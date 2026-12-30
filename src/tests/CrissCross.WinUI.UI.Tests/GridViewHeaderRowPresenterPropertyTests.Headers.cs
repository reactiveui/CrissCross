// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using GridView = CrissCross.Reactive.WinUI.UI.Controls.GridView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using GridView = CrissCross.WinUI.UI.Controls.GridView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <c>GridViewHeaderRowPresenter</c> builds its headers.</summary>
public sealed partial class GridViewHeaderRowPresenterPropertyTests
{
    /// <summary>A header takes the style of its column, or else that of the view, and can be dragged only when allowed.</summary>
    /// <param name="reorder">Whether the view allows moving columns.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task View_GivesHeadersTheirStyleAndManipulation(bool reorder)
    {
        var viewStyle = new Style(typeof(GridViewColumnHeader));
        var columnStyle = new Style(typeof(GridViewColumnHeader));
        var view = new GridView { AllowsColumnReorder = reorder, ColumnHeaderContainerStyle = viewStyle };
        view.Columns.Add(new() { Header = "own", HeaderContainerStyle = columnStyle });
        view.Columns.Add(new() { Header = "view" });
        var presenter = new GridViewHeaderRowPresenter { View = view };
        var own = (GridViewColumnHeader)presenter.Children[0];
        var shared = (GridViewColumnHeader)presenter.Children[1];

        await Assert.That(own.Style).IsSameReferenceAs(columnStyle);
        await Assert.That(shared.Style).IsSameReferenceAs(viewStyle);
        await Assert.That(own.ManipulationMode).IsEqualTo(reorder ? ManipulationModes.TranslateX : ManipulationModes.System);
    }

    /// <summary>A view without header settings leaves the headers unstyled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task View_WithoutAStyle_LeavesTheHeaderUnstyled()
    {
        var view = new GridView();
        view.Columns.Add(new() { Header = "plain" });
        var presenter = new GridViewHeaderRowPresenter { View = view };

        await Assert.That(((GridViewColumnHeader)presenter.Children[0]).Style).IsNull();
    }

    /// <summary>A click without a listener is ignored, and a header dragged without a view takes the first gap.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnHeaderClickAndStartDrag_WorkWithoutListenersOrAView()
    {
        var presenter = new GridViewHeaderRowPresenter();
        var header = new GridViewColumnHeader { Column = new() };

        presenter.OnHeaderClick(header, new());
        var started = GridViewHeaderRowPresenter.StartDrag(presenter, header);

        await Assert.That(started).IsTrue();
        await Assert.That(header.Role).IsEqualTo(GridViewColumnHeaderRole.Floating);
    }
}
