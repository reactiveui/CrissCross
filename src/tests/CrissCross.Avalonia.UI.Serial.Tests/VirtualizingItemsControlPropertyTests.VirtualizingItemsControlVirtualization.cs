// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.VirtualizingItemsControlVirtualizationPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>VirtualizingItemsControl</c>.</summary>
public sealed partial class VirtualizingItemsControlPropertyTests
{
    /// <summary>Checks only a part of a long list is made, a larger part with the cache, and the end is made on scrolling there.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task LongList_MakesOnlyTheItemsNearTheViewport()
    {
        Gen.Select(Gen.Int[Fewest, Most], Gen.Bool, Drawn.Of).Sample(MakesNearTheViewport, iter: VirtualizingItemsControlVirtualizationPropertyFixtures.Samples, threads: 1);

        await Assert.That(new VirtualizingItemsControl().CacheLengthUnit).IsFalse();
    }

    /// <summary>Checks a derived list hears each change of the cache setting, and its measure takes the size it is offered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task DerivedList_HearsTheCacheSettingAndMeasures()
    {
        Gen.Bool.Array[0, VirtualizingItemsControlVirtualizationPropertyFixtures.Samples].Sample(
            static settings =>
            {
                var list = new ExposedList();
                var held = false;
                var changes = 0;
                foreach (var setting in settings)
                {
                    changes += setting == held ? 0 : 1;
                    held = setting;
                    list.CacheLengthUnit = setting;
                }

                var size = list.MeasureAt(new(Height, Height));
                return list.Changes == changes && size.Width <= Height && size.Height <= Height;
            },
            iter: VirtualizingItemsControlVirtualizationPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(static () => new ExposedList().Hear(null!)).Throws<ArgumentNullException>();
    }
}
