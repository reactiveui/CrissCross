// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>VirtualizingScrollState</c>.</summary>
public sealed class VirtualizingScrollStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<VirtualizingScrollState>[] Members =
    [
        StateChanges.Member(
            static (VirtualizingScrollState state, VirtualizationCacheLength value) => state with { CacheLength = value },
            static state => state.CacheLength,
            [default(VirtualizationCacheLength), new VirtualizationCacheLength(1D)]),
        StateChanges.Member(
            static (VirtualizingScrollState state, VirtualizationCacheLengthUnit value) => state with { CacheLengthUnit = value },
            static state => state.CacheLengthUnit,
            StateValues.Each<VirtualizationCacheLengthUnit>()),
        StateChanges.Member(
            static (VirtualizingScrollState state, Point value) => state with { Offset = value },
            static state => state.Offset,
            [default(Point), new Point(1D, 1D)]),
        StateChanges.Member(
            static (VirtualizingScrollState state, Size value) => state with { Extent = value },
            static state => state.Extent,
            [default(Size), new Size(1D, 1D)]),
        StateChanges.Member(
            static (VirtualizingScrollState state, Size value) => state with { Viewport = value },
            static state => state.Viewport,
            [default(Size), new Size(1D, 1D)]),
        StateChanges.Member(
            static (VirtualizingScrollState state, Visibility value) => state with { PreviousVerticalScrollBarVisibility = value },
            static state => state.PreviousVerticalScrollBarVisibility,
            StateValues.Each<Visibility>()),
        StateChanges.Member(
            static (VirtualizingScrollState state, Visibility value) => state with { PreviousHorizontalScrollBarVisibility = value },
            static state => state.PreviousHorizontalScrollBarVisibility,
            StateValues.Each<Visibility>()),
        StateChanges.Member(
            static (VirtualizingScrollState state, ScrollDirection value) => state with { MouseWheelScrollDirection = value },
            static state => state.MouseWheelScrollDirection,
            StateValues.Each<ScrollDirection>()),
        StateChanges.Member(
            static (VirtualizingScrollState state, ItemRange value) => state with { ItemRange = value },
            static state => state.ItemRange,
            [default(ItemRange), new ItemRange(1, 1)]),
        StateChanges.Member(
            static (VirtualizingScrollState state, IRecyclingItemContainerGenerator? value) => state with { RecyclingItemContainerGenerator = value },
            static state => state.RecyclingItemContainerGenerator,
            StateValues.OrNull<IRecyclingItemContainerGenerator>([.. StateValues.Instances<ItemContainerGenerator>()])),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(VirtualizingScrollState), Members)).ThrowsNothing();
}
