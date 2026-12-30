// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Interop;
#else
namespace CrissCross.WPF.UI.Interop;
#endif

/// <summary>A display state and amounts to give a window's taskbar progress bar.</summary>
internal readonly record struct TaskbarProgressRequest
{
    /// <summary>The window.</summary>
    private readonly IntPtr _window;

    /// <summary>Initializes a new instance of the <see cref="TaskbarProgressRequest"/> struct.</summary>
    /// <param name="window">The window.</param>
    /// <param name="progress">The state and amounts, already bounded.</param>
    internal TaskbarProgressRequest(IntPtr window, BoundedProgress progress)
    {
        _window = window;
        Progress = progress;
    }

    /// <summary>Gets the state and amounts.</summary>
    internal BoundedProgress Progress { get; }

    /// <summary>Gives the window's progress bar the state and, where the state shows one, the amount.</summary>
    /// <param name="list">The taskbar list.</param>
    internal void Send(ShObjIdl.ITaskbarList4 list)
    {
        var (flag, completed, total) = Progress;
        list.SetProgressState(_window, flag);

        if (flag is ShObjIdl.ProgressFlag.TBPF_INDETERMINATE or ShObjIdl.ProgressFlag.TBPF_NOPROGRESS)
        {
            return;
        }

        list.SetProgressValue(_window, Convert.ToUInt64(completed), Convert.ToUInt64(total));
    }
}
