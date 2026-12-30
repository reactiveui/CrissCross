// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <content>The native side of the provider.</content>
internal sealed partial class WindowsTextProvider : INativeTextProvider
{
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    object[] INativeTextProvider.GetSelection() => [.. GetSelection()];

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    object[] INativeTextProvider.GetVisibleRanges() => [.. GetVisibleRanges()];

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    INativeTextRangeProvider INativeTextProvider.RangeFromChild(INativeRawElementProviderSimple childElement) =>
        WindowsNativeProvider.Native<INativeTextRangeProvider>(RangeFromChild(WindowsNativeProvider.Public<IWindowsRawElementProviderSimple>(childElement)))!;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    INativeTextRangeProvider INativeTextProvider.RangeFromPoint(WindowsAutomationPoint point) =>
        WindowsNativeProvider.Native<INativeTextRangeProvider>(RangeFromPoint(point))!;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    INativeTextRangeProvider INativeTextProvider.GetDocumentRange() => WindowsNativeProvider.Native<INativeTextRangeProvider>(GetDocumentRange())!;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    int INativeTextProvider.GetSupportedTextSelection() => (int)GetSupportedTextSelection();
}
