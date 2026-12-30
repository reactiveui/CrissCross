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
    private sealed partial class ValueAdapter : INativeValueProvider
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        void INativeValueProvider.SetValue(string value) => SetValue(value);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        string INativeValueProvider.ReadValue() => ReadValue();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        bool INativeValueProvider.ReadIsReadOnly() => ReadIsReadOnly();
    }
}
