// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Border = Microsoft.UI.Xaml.Controls.Border;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using GridView = CrissCross.Reactive.WinUI.UI.Controls.GridView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using GridView = CrissCross.WinUI.UI.Controls.GridView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the parts of the column view that may be missing.</summary>
public sealed partial class ListViewOperationsTests
{
    /// <summary>The offset of the header row before it is updated.</summary>
    private const double Offset = 10D;

    /// <summary>An element that is not an item container is left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateContainer_OfAnotherElement_LeavesItAlone()
    {
        var other = new Border { Tag = "kept" };

        ListViewOperations.UpdateContainer(other, new(), ListViewViewState.GridView);

        await Assert.That(other.Tag).IsEqualTo("kept");
    }

    /// <summary>A header row of a template without a scroll viewer starts at the left.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateHeaderRow_WithoutAScrollViewer_StartsAtTheLeft()
    {
        var view = new GridView();
        var headers = new GridViewHeaderRowPresenter { HorizontalOffset = Offset };

        ListViewOperations.UpdateHeaderRow(new() { HeaderRow = headers }, view);

        await Assert.That(headers.View).IsSameReferenceAs(view);
        await Assert.That(headers.HorizontalOffset).IsEqualTo(0D);
    }
}
