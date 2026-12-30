// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>VirtualizingGridView</c>.</summary>
public sealed class VirtualizingGridViewPropertyTests
{
    /// <summary>Verifies initialization turns on paged caching, grouping virtualization and the wrap panel.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnInitialized_SetsUpVirtualization()
    {
        var view = new ExposedGridView();
        view.ExposedOnInitialized();
        var initialized = view.PanelInitializations > 0;
        var before = view.PanelInitializations;
        view.ExposedInitializeItemsPanel();
        await Assert.That(initialized
            && view.PanelInitializations == before + 1
            && VirtualizingPanel.GetCacheLengthUnit(view) == VirtualizationCacheLengthUnit.Page
            && VirtualizingPanel.GetCacheLength(view) == new VirtualizationCacheLength(1)
            && VirtualizingPanel.GetIsVirtualizingWhenGrouping(view)
            && view.ItemsPanel.VisualTree.Type == typeof(VirtualizingWrapPanel)).IsTrue();
    }
}
