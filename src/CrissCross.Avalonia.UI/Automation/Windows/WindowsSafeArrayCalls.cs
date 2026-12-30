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

/// <summary>The system functions that make, open and free the arrays UI Automation takes. Tests replace them to run off Windows.</summary>
/// <param name="Create">Makes a vector of a variant type and length, counting from zero.</param>
/// <param name="Lock">Locks an array and gets its elements.</param>
/// <param name="Unlock">Unlocks an array.</param>
/// <param name="Free">Frees an unlocked array of a variant type, releasing what it holds.</param>
internal readonly record struct WindowsSafeArrayCalls(Func<ushort, int, nint> Create, Func<nint, nint> Lock, Action<nint> Unlock, Action<nint, ushort> Free)
{
    /// <summary>The message of a call made off Windows.</summary>
    private const string RequiresWindows = "Automation arrays require Windows.";

    /// <summary>Gets the functions of Windows.</summary>
    [SupportedOSPlatform("windows")]
    internal static WindowsSafeArrayCalls Native => new(NativeMethods.CreateArray, NativeMethods.LockArray, NativeMethods.UnlockArray, NativeMethods.FreeArray);

    /// <summary>Gets the functions of a system without these arrays, which all refuse.</summary>
    internal static WindowsSafeArrayCalls Unavailable { get; } = new(
        static (_, _) => throw new PlatformNotSupportedException(RequiresWindows),
        static _ => throw new PlatformNotSupportedException(RequiresWindows),
        static _ => throw new PlatformNotSupportedException(RequiresWindows),
        static (_, _) => throw new PlatformNotSupportedException(RequiresWindows));

    /// <summary>Gets or sets the functions the marshallers use.</summary>
    internal static WindowsSafeArrayCalls Current { get; set; } = Initial();

    /// <summary>Gets the functions this system starts with.</summary>
    /// <returns>The functions of Windows, or the ones that refuse.</returns>
    [ExcludeFromCodeCoverage]
    private static WindowsSafeArrayCalls Initial() => OperatingSystem.IsWindows() ? Native : Unavailable;
}
