// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using System.Threading;
namespace CrissCross.Reactive.WPF.UI.Designer;
#else
namespace CrissCross.WPF.UI.Designer;
#endif

/// <summary>Distinguishes running in a XAML designer from running under a debugger.</summary>
public static class DesignerHelper
{
    /// <summary>The design-mode setting read from WPF metadata, or null until first read.</summary>
    /// <remarks>Any thread may ask, so the value is published as one reference.</remarks>
    private static DesignerHelperState? _state;

    /// <summary>Gets a value indicating whether WPF reports design mode. The result is cached.</summary>
    public static bool IsInDesignMode => IsCurrentAppInDebugMode();

    /// <summary>Gets a value indicating whether a debugger is attached to the process.</summary>
    public static bool IsDebugging => Debugger.IsAttached;

    /// <summary>Reads and caches the default design-mode flag from WPF.</summary>
    /// <returns>True when the flag indicates design mode; otherwise, false.</returns>
    private static bool IsCurrentAppInDebugMode()
    {
        if (Volatile.Read(ref _state) is { } known)
        {
            return known.IsInDesignMode;
        }

        var state = new DesignerHelperState((bool)DesignerProperties.IsInDesignModeProperty.GetMetadata(typeof(DependencyObject)).DefaultValue);

        Volatile.Write(ref _state, state);

        return state.IsInDesignMode;
    }
}
