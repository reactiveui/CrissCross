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
internal sealed partial class WindowsTextRangeProvider : INativeTextRangeProvider
{
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    INativeTextRangeProvider INativeTextRangeProvider.Clone() => WindowsNativeProvider.Native<INativeTextRangeProvider>(Clone())!;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool INativeTextRangeProvider.Compare(INativeTextRangeProvider range) => Compare(WindowsNativeProvider.Public<IWindowsTextRangeProvider>(range));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    int INativeTextRangeProvider.CompareEndpoints(WindowsTextPatternRangeEndpoint endpoint, INativeTextRangeProvider targetRange, WindowsTextPatternRangeEndpoint targetEndpoint) =>
        CompareEndpoints(endpoint, WindowsNativeProvider.Public<IWindowsTextRangeProvider>(targetRange), targetEndpoint);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void INativeTextRangeProvider.ExpandToEnclosingUnit(WindowsTextUnit unit) => ExpandToEnclosingUnit(unit);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    INativeTextRangeProvider? INativeTextRangeProvider.FindAttribute(int attributeId, object value, bool backward) =>
        WindowsNativeProvider.Native<INativeTextRangeProvider>(FindAttribute(attributeId, value, backward));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    INativeTextRangeProvider? INativeTextRangeProvider.FindText(string text, bool backward, bool ignoreCase) =>
        WindowsNativeProvider.Native<INativeTextRangeProvider>(FindText(text, backward, ignoreCase));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    object INativeTextRangeProvider.GetAttributeValue(int attributeId) => GetAttributeValue(attributeId);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    double[] INativeTextRangeProvider.GetBoundingRectangles() => GetBoundingRectangles();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    INativeRawElementProviderSimple INativeTextRangeProvider.GetEnclosingElement() =>
        WindowsNativeProvider.Native<INativeRawElementProviderSimple>(GetEnclosingElement())!;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    string INativeTextRangeProvider.GetText(int maxLength) => GetText(maxLength);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    int INativeTextRangeProvider.Move(WindowsTextUnit unit, int count) => Move(unit, count);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    int INativeTextRangeProvider.MoveEndpointByUnit(WindowsTextPatternRangeEndpoint endpoint, WindowsTextUnit unit, int count) =>
        MoveEndpointByUnit(endpoint, unit, count);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void INativeTextRangeProvider.MoveEndpointByRange(WindowsTextPatternRangeEndpoint endpoint, INativeTextRangeProvider targetRange, WindowsTextPatternRangeEndpoint targetEndpoint) =>
        MoveEndpointByRange(endpoint, WindowsNativeProvider.Public<IWindowsTextRangeProvider>(targetRange), targetEndpoint);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void INativeTextRangeProvider.Select() => Select();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void INativeTextRangeProvider.AddToSelection() => AddToSelection();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void INativeTextRangeProvider.RemoveFromSelection() => RemoveFromSelection();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void INativeTextRangeProvider.ScrollIntoView(bool alignToTop) => ScrollIntoView(alignToTop);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    object[] INativeTextRangeProvider.GetChildren() => [.. GetChildren()];
}
