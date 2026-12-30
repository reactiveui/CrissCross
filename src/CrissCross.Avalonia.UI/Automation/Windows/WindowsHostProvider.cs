// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>A provider that Windows supplies, such as the one of a window.</summary>
/// <param name="Native">The object Windows gave.</param>
internal sealed record WindowsHostProvider(INativeRawElementProviderSimple Native) : IWindowsRawElementProviderSimple
{
    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int GetProviderOptions() => Native.GetProviderOptions();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object? GetPatternProvider(int patternId) => Native.GetPatternProvider(patternId);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object? GetPropertyValue(int propertyId) => Native.GetPropertyValue(propertyId);

    /// <inheritdoc/>
    public IWindowsRawElementProviderSimple? GetHostRawElementProvider() =>
        Native.GetHostRawElementProvider() is { } host ? WindowsNativeProvider.Public<IWindowsRawElementProviderSimple>(host) : null;
}
