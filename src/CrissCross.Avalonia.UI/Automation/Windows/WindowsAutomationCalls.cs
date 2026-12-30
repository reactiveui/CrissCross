// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.Versioning;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>
/// The calls one automation registration makes into Windows. Each one defaults to <see cref="WindowsAutomationNative"/>,
/// so the decisions about what to announce can run where Windows UI Automation does not exist.
/// </summary>
[SupportedOSPlatform("windows")]
internal sealed class WindowsAutomationCalls
{
    /// <summary>Gets the call that announces an event.</summary>
    internal Action<IWindowsRawElementProviderSimple, int> RaiseEvent { get; init; } = WindowsAutomationNative.RaiseEvent;

    /// <summary>Gets the call that announces a property change.</summary>
    internal Action<IWindowsRawElementProviderSimple, int, object?, object?> RaisePropertyChanged { get; init; } = WindowsAutomationNative.RaisePropertyChanged;

    /// <summary>Gets the call that announces changed children.</summary>
    internal Action<IWindowsRawElementProviderSimple> RaiseChildrenChanged { get; init; } = WindowsAutomationNative.RaiseChildrenChanged;

    /// <summary>Gets the call that reads the provider Windows supplies for a window.</summary>
    internal Func<nint, IWindowsRawElementProviderSimple?> HostProvider { get; init; } = WindowsAutomationNative.HostProvider;

    /// <summary>Gets the call that answers a window message with a provider.</summary>
    internal Func<nint, nint, nint, IWindowsRawElementProviderSimple, nint> ReturnProvider { get; init; } = WindowsAutomationNative.ReturnProvider;

    /// <summary>Gets the call that reads the reserved value for an attribute that differs across a range.</summary>
    internal Func<object> MixedAttributeValue { get; init; } = WindowsAutomationNative.GetReservedMixedAttributeValue;

    /// <summary>Gets the call that reads the reserved value for an attribute that is not supported.</summary>
    internal Func<object> NotSupportedAttributeValue { get; init; } = WindowsAutomationNative.GetReservedNotSupportedValue;
}
