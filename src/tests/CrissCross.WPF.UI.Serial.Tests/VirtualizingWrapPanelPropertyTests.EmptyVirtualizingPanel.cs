// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using Size = System.Windows.Size;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>VirtualizingWrapPanel</c>.</summary>
public sealed partial class VirtualizingWrapPanelPropertyTests
{
    /// <summary>The largest offset requested.</summary>
    private const int Furthest = 1000;

    /// <summary>Verifies a panel with no items stays at the origin wherever it is asked to scroll.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NewPanel_StaysAtTheOrigin() =>
        await Assert.That(await UiProperty.Sample(
            static () => new EmptyPanel(),
            Gen.Int[-Furthest, Furthest],
            static (panel, offset) =>
            {
                panel.SetVerticalOffset(offset);
                panel.SetHorizontalOffset(offset);
                return DoubleComparison.AreClose(panel.VerticalOffset, 0)
                    && DoubleComparison.AreClose(panel.HorizontalOffset, 0)
                    && DoubleComparison.AreClose(panel.ExtentHeight, 0)
                    && DoubleComparison.AreClose(panel.ExtentWidth, 0);
            })).IsTrue();

    /// <summary>The smallest possible panel: nothing to show and nowhere to scroll.</summary>
    [DebuggerDisplay("EmptyPanel")]
    private sealed class EmptyPanel : VirtualizingWrapPanel
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override Size CalculateExtent(Size availableSize) => default;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override ItemRange UpdateItemRange() => default;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override double GetLineUpScrollAmount() => 0;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override double GetLineDownScrollAmount() => 0;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override double GetLineLeftScrollAmount() => 0;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override double GetLineRightScrollAmount() => 0;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override double GetMouseWheelUpScrollAmount() => 0;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override double GetMouseWheelDownScrollAmount() => 0;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override double GetMouseWheelLeftScrollAmount() => 0;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override double GetMouseWheelRightScrollAmount() => 0;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override double GetPageUpScrollAmount() => 0;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override double GetPageDownScrollAmount() => 0;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override double GetPageLeftScrollAmount() => 0;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected override double GetPageRightScrollAmount() => 0;
    }
}
