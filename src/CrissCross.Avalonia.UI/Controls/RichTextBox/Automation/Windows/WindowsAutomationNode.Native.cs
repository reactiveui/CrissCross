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
internal sealed partial class WindowsAutomationNode : INativeRawElementProviderSimple, INativeRawElementProviderFragment, INativeRawElementProviderFragmentRoot
{
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    int INativeRawElementProviderSimple.GetProviderOptions() => GetProviderOptions();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    object? INativeRawElementProviderSimple.GetPatternProvider(int patternId) => GetPatternProvider(patternId);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    object? INativeRawElementProviderSimple.GetPropertyValue(int propertyId) => GetPropertyValue(propertyId);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    INativeRawElementProviderSimple? INativeRawElementProviderSimple.GetHostRawElementProvider() =>
        WindowsNativeProvider.Native<INativeRawElementProviderSimple>(GetHostRawElementProvider());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    INativeRawElementProviderFragment? INativeRawElementProviderFragment.Navigate(WindowsNavigateDirection direction) =>
        WindowsNativeProvider.Native<INativeRawElementProviderFragment>(Navigate(direction));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    int[] INativeRawElementProviderFragment.GetRuntimeId() => GetRuntimeId();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    WindowsAutomationRect INativeRawElementProviderFragment.GetBoundingRectangle() => GetBoundingRectangle();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    object[] INativeRawElementProviderFragment.GetEmbeddedFragmentRoots() => [.. GetEmbeddedFragmentRoots()];

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void INativeRawElementProviderFragment.SetFocus() => SetFocus();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    INativeRawElementProviderFragmentRoot INativeRawElementProviderFragment.GetFragmentRoot() =>
        WindowsNativeProvider.Native<INativeRawElementProviderFragmentRoot>(GetFragmentRoot())!;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    INativeRawElementProviderFragment? INativeRawElementProviderFragmentRoot.ElementProviderFromPoint(double x, double y) =>
        WindowsNativeProvider.Native<INativeRawElementProviderFragment>(ElementProviderFromPoint(x, y));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    INativeRawElementProviderFragment? INativeRawElementProviderFragmentRoot.GetFocus() =>
        WindowsNativeProvider.Native<INativeRawElementProviderFragment>(GetFocus());
}
