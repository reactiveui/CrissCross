// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using BreadcrumbBar = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBar;
using BreadcrumbBarItem = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBarItem;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using BreadcrumbBar = CrissCross.WinUI.UI.Controls.BreadcrumbBar;
using BreadcrumbBarItem = CrissCross.WinUI.UI.Controls.BreadcrumbBarItem;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>BreadcrumbBar</c>.</summary>
public sealed partial class BreadcrumbBarPropertyTests
{
    /// <summary>After any change of the items only the last one is marked as the last.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnItemsChanged_MarksOnlyTheLastItem() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Bool.Array[1, 8],
            static (panel, changes) =>
            {
                var bar = new BreadcrumbBar();
                _ = ShownSamples.Place(panel, bar);
                foreach (var add in changes)
                {
                    if (add || bar.Items.Count == 0)
                    {
                        bar.Items.Add("part");
                    }
                    else
                    {
                        bar.Items.RemoveAt(0);
                    }

                    bar.UpdateLayout();
                }

                for (var index = 0; index < bar.Items.Count; index++)
                {
                    if (bar.ContainerFromIndex(index) is BreadcrumbBarItem item && item.IsLast != (index == bar.Items.Count - 1))
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
}
