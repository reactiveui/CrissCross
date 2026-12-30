// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using GridViewColumn = CrissCross.Reactive.WinUI.UI.Controls.GridViewColumn;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using GridViewColumn = CrissCross.WinUI.UI.Controls.GridViewColumn;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how a <c>GridViewColumn</c> fits its content.</summary>
public sealed class GridViewColumnTests
{
    /// <summary>A wide cell.</summary>
    private const double Wide = 80D;

    /// <summary>A narrow cell.</summary>
    private const double Narrow = 30D;

    /// <summary>Fitting forgets the widest cell, so the column follows the cells measured next.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FitToContent_FollowsTheCellsMeasuredNext()
    {
        var column = new GridViewColumn { Width = Wide };

        column.FitToContent();
        column.IncludeContentWidth(Narrow);

        await Assert.That(double.IsNaN(column.Width)).IsTrue();
        await Assert.That(column.ActualWidth).IsEqualTo(Narrow);
    }

    /// <summary>Setting the binding the column already has changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisplayMemberBinding_SetAgain_IsKept()
    {
        var binding = new Microsoft.UI.Xaml.Data.Binding();
        var column = new GridViewColumn { DisplayMemberBinding = binding };

        column.DisplayMemberBinding = binding;

        await Assert.That(column.DisplayMemberBinding).IsSameReferenceAs(binding);
    }
}
