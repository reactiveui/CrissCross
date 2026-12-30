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
    private sealed partial class SelectionAdapter : INativeSelectionProvider
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        object[] INativeSelectionProvider.GetSelection() => [.. GetSelection()];

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        bool INativeSelectionProvider.ReadCanSelectMultiple() => ReadCanSelectMultiple();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        bool INativeSelectionProvider.ReadIsSelectionRequired() => ReadIsSelectionRequired();
    }
}
