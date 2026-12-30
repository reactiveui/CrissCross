// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Calls a provider the way native code does: through its COM vtable.</summary>
internal static class NativeProxy
{
    /// <summary>Wrappers of its own, so that a reference to our object is wrapped again instead of being unwrapped.</summary>
    private static readonly StrategyBasedComWrappers Wrappers = new();

    /// <summary>Gets a caller of a provider through one of its native interfaces.</summary>
    /// <typeparam name="T">The native interface.</typeparam>
    /// <param name="provider">The provider.</param>
    /// <returns>The caller.</returns>
    internal static T Of<T>(object provider)
        where T : class
    {
        var reference = WindowsVariant.Reference(WindowsNativeProvider.Native<T>(provider)!);
        try
        {
            return (T)Wrappers.GetOrCreateObjectForComInstance(reference, CreateObjectFlags.UniqueInstance);
        }
        finally
        {
            _ = Marshal.Release(reference);
        }
    }
}
