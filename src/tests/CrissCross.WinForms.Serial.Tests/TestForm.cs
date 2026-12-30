// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>A form whose protected lifecycle members the tests can raise.</summary>
internal sealed class TestForm : NavigationForm
{
    /// <summary>Raises the load event.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void RaiseLoad() => OnLoad(EventArgs.Empty);

    /// <summary>Releases unmanaged resources only, as a finalizer does.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ReleaseUnmanaged() => Dispose(false);
}
