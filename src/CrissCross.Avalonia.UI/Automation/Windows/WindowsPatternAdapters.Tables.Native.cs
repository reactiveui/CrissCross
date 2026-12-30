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
    private sealed partial class ScrollItemAdapter : INativeScrollItemProvider
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        void INativeScrollItemProvider.ScrollIntoView() => ScrollIntoView();
    }

    /// <content>The native side of the provider.</content>
    private sealed partial class TableAdapter : INativeGridProvider, INativeTableProvider
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        INativeRawElementProviderSimple INativeGridProvider.GetItem(int row, int column) =>
            WindowsNativeProvider.Native<INativeRawElementProviderSimple>(GetItem(row, column))!;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        int INativeGridProvider.GetRowCount() => GetRowCount();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        int INativeGridProvider.GetColumnCount() => GetColumnCount();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        object[] INativeTableProvider.GetRowHeaders() => [.. GetRowHeaders()];

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        object[] INativeTableProvider.GetColumnHeaders() => [.. GetColumnHeaders()];

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        int INativeTableProvider.GetRowOrColumnMajor() => GetRowOrColumnMajor();
    }

    /// <content>The native side of the provider.</content>
    private sealed partial class CellAdapter : INativeGridItemProvider, INativeTableItemProvider
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        int INativeGridItemProvider.GetRow() => GetRow();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        int INativeGridItemProvider.GetColumn() => GetColumn();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        int INativeGridItemProvider.GetRowSpan() => GetRowSpan();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        int INativeGridItemProvider.GetColumnSpan() => GetColumnSpan();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        INativeRawElementProviderSimple INativeGridItemProvider.GetContainingGrid() =>
            WindowsNativeProvider.Native<INativeRawElementProviderSimple>(GetContainingGrid())!;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        object[] INativeTableItemProvider.GetRowHeaderItems() => [.. GetRowHeaderItems()];

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        object[] INativeTableItemProvider.GetColumnHeaderItems() => [.. GetColumnHeaderItems()];
    }
}
