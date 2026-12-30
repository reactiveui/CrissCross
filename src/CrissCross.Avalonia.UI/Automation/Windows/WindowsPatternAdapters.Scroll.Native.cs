// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <content>The native side of the adapters.</content>
internal static partial class WindowsPatternAdapters
{
    /// <content>The native side of the provider.</content>
    private sealed partial class ScrollAdapter : INativeScrollProvider
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        void INativeScrollProvider.Scroll(int horizontalAmount, int verticalAmount) => Scroll(horizontalAmount, verticalAmount);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        void INativeScrollProvider.SetScrollPercent(double horizontalPercent, double verticalPercent) =>
            SetScrollPercent(horizontalPercent, verticalPercent);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        double INativeScrollProvider.GetHorizontalScrollPercent() => GetHorizontalScrollPercent();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        double INativeScrollProvider.GetVerticalScrollPercent() => GetVerticalScrollPercent();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        double INativeScrollProvider.GetHorizontalViewSize() => GetHorizontalViewSize();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        double INativeScrollProvider.GetVerticalViewSize() => GetVerticalViewSize();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        bool INativeScrollProvider.ReadHorizontallyScrollable() => ReadHorizontallyScrollable();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        bool INativeScrollProvider.ReadVerticallyScrollable() => ReadVerticallyScrollable();
    }
}
