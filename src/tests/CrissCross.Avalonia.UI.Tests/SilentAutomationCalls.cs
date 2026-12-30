// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Makes automation registrations that tell Windows nothing, so they run anywhere.</summary>
[SupportedOSPlatform("windows")]
internal static class SilentAutomationCalls
{
    /// <summary>Stands for the value UI Automation reserves for an attribute that varies.</summary>
    internal static readonly object Mixed = new();

    /// <summary>Stands for the value UI Automation reserves for an attribute it does not have.</summary>
    internal static readonly object NotSupported = new();

    /// <summary>Registers a window whose events and properties go nowhere.</summary>
    /// <param name="window">The window.</param>
    /// <returns>The registration.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static WindowsAutomationContext Context(Window window) => Context(window, static () => NotSupported);

    /// <summary>Registers a window that raises nothing and has no host provider.</summary>
    /// <param name="window">The window.</param>
    /// <param name="notSupported">Gets the value that stands for an attribute that is not supported.</param>
    /// <returns>The registration.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static WindowsAutomationContext Context(Window window, Func<object> notSupported) => Context(window, notSupported, static _ => null);

    /// <summary>Registers a window that raises nothing.</summary>
    /// <param name="window">The window.</param>
    /// <param name="notSupported">Gets the value that stands for an attribute that is not supported.</param>
    /// <param name="host">Gets the host provider of a window handle.</param>
    /// <returns>The registration.</returns>
    internal static WindowsAutomationContext Context(Window window, Func<object> notSupported, Func<nint, IWindowsRawElementProviderSimple?> host) => new(window)
    {
        Calls = new()
        {
            RaiseEvent = static (_, _) => { },
            RaisePropertyChanged = static (_, _, _, _) => { },
            RaiseChildrenChanged = static _ => { },
            HostProvider = host,
            MixedAttributeValue = static () => Mixed,
            NotSupportedAttributeValue = notSupported,
        },
    };
}
