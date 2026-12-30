// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Interop;
#else
namespace CrissCross.WPF.UI.Interop;
#endif

/// <summary>A display state to give a window's taskbar progress bar.</summary>
internal readonly record struct TaskbarStateRequest
{
    /// <summary>The window.</summary>
    private readonly IntPtr _window;

    /// <summary>Initializes a new instance of the <see cref="TaskbarStateRequest"/> struct.</summary>
    /// <param name="window">The window.</param>
    /// <param name="flag">The display state.</param>
    internal TaskbarStateRequest(IntPtr window, ShObjIdl.ProgressFlag flag)
    {
        _window = window;
        Flag = flag;
    }

    /// <summary>Gets the display state.</summary>
    internal ShObjIdl.ProgressFlag Flag { get; }

    /// <summary>Gives the window's progress bar the state.</summary>
    /// <param name="list">The taskbar list.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Send(ShObjIdl.ITaskbarList4 list) => list.SetProgressState(_window, Flag);
}
