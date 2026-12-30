// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>GridView</c>.</summary>
public sealed partial class GridViewPropertyTests
{
    /// <summary>The view keeps the columns it is given, in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Columns_KeepTheOrder() =>
        await Assert.That(await UiProperty.Sample(
            static () => new GridView(),
            Gen.Int[0, 100].Array[0, 6],
            static (view, widths) =>
            {
                view.Columns.Clear();
                foreach (var width in widths)
                {
                    view.Columns.Add(new GridViewColumn { Width = width });
                }

                if (view.Columns.Count != widths.Length)
                {
                    return false;
                }

                for (var i = 0; i < widths.Length; i++)
                {
                    if ((int)view.Columns[i].Width != widths[i])
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
}
