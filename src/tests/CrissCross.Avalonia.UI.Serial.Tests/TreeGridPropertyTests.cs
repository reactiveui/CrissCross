// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using CsCheck;
using Size = Avalonia.Size;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <c>TreeGrid</c>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class TreeGridPropertyTests
{
    /// <summary>Checks a tree grid starts with its own empty headers and lets a subclass react.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TreeGrid_StartsWithItsOwnHeaders()
    {
        var first = new ExposedTreeGrid();
        first.Raise();

        await Assert.That(first.Headers).IsEmpty();
        await Assert.That(first.Headers).IsNotSameReferenceAs(new ExposedTreeGrid().Headers);
    }

    /// <summary>A tree grid that raises its change hooks.</summary>
    private sealed class ExposedTreeGrid : TreeGrid
    {
        /// <summary>Raises the hooks.</summary>
        internal void Raise()
        {
            OnHeadersChanged();
            OnContentChanged();
        }
    }
}
