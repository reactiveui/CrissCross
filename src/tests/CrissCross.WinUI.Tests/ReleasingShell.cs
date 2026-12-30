// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>A shell that exposes its protected disposal.</summary>
internal sealed partial class ReleasingShell : NavigationShell
{
    /// <summary>Creates a shell. The tests that run in parallel only name the type.</summary>
    /// <param name="hostName">The navigation host name.</param>
    /// <returns>The shell.</returns>
    internal static ReleasingShell Create(string hostName) => new() { HostName = hostName };

    /// <summary>Calls the protected disposal.</summary>
    /// <param name="disposing">Whether to release managed resources.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Release(bool disposing) => Dispose(disposing);
}
