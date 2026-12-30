// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>A window that records its activation hook and exposes its protected disposal.</summary>
internal sealed partial class RecordingWindow : NavigationWindow
{
    /// <summary>Gets what happened, in order.</summary>
    public List<string> Events { get; } = [];

    /// <summary>Calls the protected disposal.</summary>
    /// <param name="disposing">Whether to release managed resources.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Release(bool disposing) => Dispose(disposing);

    /// <inheritdoc/>
    protected override void OnActivated()
    {
        base.OnActivated();
        Events.Add("hook");
    }
}
