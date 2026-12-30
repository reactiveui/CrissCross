// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls.Primitives;

#if REACTIVE_SHIM
using GridViewColumn = CrissCross.Reactive.WinUI.UI.Controls.GridViewColumn;
using GridViewColumnHeader = CrissCross.Reactive.WinUI.UI.Controls.GridViewColumnHeader;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using GridViewColumn = CrissCross.WinUI.UI.Controls.GridViewColumn;
using GridViewColumnHeader = CrissCross.WinUI.UI.Controls.GridViewColumnHeader;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the resize handle of <c>GridViewColumnHeader</c>.</summary>
public sealed partial class GridViewColumnHeaderPropertyTests
{
    /// <summary>The width before a drag.</summary>
    private const double StartWidth = 100D;

    /// <summary>How far the handle moves.</summary>
    private const double Moved = 25D;

    /// <summary>A drag to the left that is longer than the column.</summary>
    private const double TooFar = 200D;

    /// <summary>A drag of the handle marks the header as resizing, changes the column width and never goes below zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GripperDrag_ChangesTheColumnWidth()
    {
        var column = new GridViewColumn { Width = StartWidth };
        var header = new GridViewColumnHeader { Column = column };

        header.OnGripperDragStarted(header, new(0D, 0D));
        var started = header.IsResizing;
        header.OnGripperDragDelta(header, new(Moved, 0D));
        var widened = column.Width;
        header.OnGripperDragDelta(header, new(-TooFar, 0D));
        var narrowest = column.Width;
        header.OnGripperDragCompleted(header, new(0D, 0D, false));

        await Assert.That(started).IsTrue();
        await Assert.That(header.IsResizing).IsFalse();
        await Assert.That(widened).IsEqualTo(StartWidth + Moved);
        await Assert.That(narrowest).IsEqualTo(0D);
    }

    /// <summary>A double tap on the handle fits the column to its content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GripperDoubleTap_FitsTheColumn()
    {
        var column = new GridViewColumn { Width = StartWidth };
        var header = new GridViewColumnHeader { Column = column };
        var data = new Microsoft.UI.Xaml.Input.DoubleTappedRoutedEventArgs();

        header.OnGripperDoubleTapped(header, data);

        await Assert.That(double.IsNaN(column.Width)).IsTrue();
        await Assert.That(data.Handled).IsTrue();
    }

    /// <summary>A handle of a header without a column changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GripperEvents_WithoutAColumn_DoNothing()
    {
        var header = new GridViewColumnHeader();
        var data = new Microsoft.UI.Xaml.Input.DoubleTappedRoutedEventArgs();

        header.OnGripperDragDelta(header, new(Moved, 0D));
        header.OnGripperDoubleTapped(header, data);

        await Assert.That(header.Column).IsNull();
        await Assert.That(data.Handled).IsTrue();
    }
}
