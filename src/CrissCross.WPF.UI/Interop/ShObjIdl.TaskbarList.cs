// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Interop;
#else
namespace CrissCross.WPF.UI.Interop;
#endif

/// <content>
/// The taskbar list COM object. Modern .NET uses generated COM wrappers, which trimming and native compilation keep.
/// .NET Framework cannot run those, so it calls the methods it needs through the object's method table.
/// </content>
internal static partial class ShObjIdl
{
    /// <summary>The <c>CLSCTX_SERVER</c> value of <c>combaseapi.h</c>, which built-in COM activation asks for.</summary>
    private const uint ClassContextServer = 0x15;

    /// <summary>The class of the taskbar list, <c>CLSID_TaskbarList</c>.</summary>
    private static readonly Guid TaskbarListClass = new("56FDF344-FD6D-11d0-958A-006097C9A090");

    /// <summary>Sets how a window's taskbar button shows progress.</summary>
    /// <param name="window">The window.</param>
    /// <param name="flag">The display state.</param>
    /// <returns><see langword="false"/> if Windows has no such taskbar interface.</returns>
    /// <exception cref="COMException">The taskbar list cannot be created.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool ShowProgressState(IntPtr window, ProgressFlag flag) =>
        Use(CreateTaskbarList(), new TaskbarStateRequest(window, flag), static (list, request) => request.Send(list));

    /// <summary>Sets the display state of a window's taskbar progress bar and, where it shows one, the amount.</summary>
    /// <param name="window">The window.</param>
    /// <param name="flag">The display state.</param>
    /// <param name="completed">The amount completed. It is kept between zero and the total.</param>
    /// <param name="total">The whole amount. Zero or less shows no progress.</param>
    /// <returns><see langword="false"/> if Windows has no such taskbar interface.</returns>
    /// <exception cref="COMException">The taskbar list cannot be created.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool ShowProgressValue(IntPtr window, ProgressFlag flag, int completed, int total) =>
        Use(CreateTaskbarList(), new TaskbarProgressRequest(window, BoundProgress(flag, completed, total)), static (list, request) => request.Send(list));

    /// <summary>Initializes a task bar list, uses it and releases it.</summary>
    /// <typeparam name="TState">What the use needs.</typeparam>
    /// <param name="taskbarList">The list, or null when the shell does not offer one.</param>
    /// <param name="state">Passed to <paramref name="use"/>.</param>
    /// <param name="use">The calls made on the list.</param>
    /// <returns><see langword="true"/> if there was a list to use.</returns>
    internal static bool Use<TState>(ITaskbarList4? taskbarList, TState state, Action<ITaskbarList4, TState> use)
    {
        if (taskbarList is null)
        {
            return false;
        }

        try
        {
            taskbarList.HrInit();
            use(taskbarList, state);
            return true;
        }
        finally
        {
            Release(taskbarList);
        }
    }

    /// <summary>Keeps a progress amount inside what the taskbar can show.</summary>
    /// <param name="flag">The display state asked for.</param>
    /// <param name="completed">The amount completed.</param>
    /// <param name="total">The whole amount.</param>
    /// <returns>The state and amounts to send. A state that shows an amount has none when the total is not positive.</returns>
    internal static BoundedProgress BoundProgress(ProgressFlag flag, int completed, int total)
    {
        if (flag is ProgressFlag.TBPF_INDETERMINATE or ProgressFlag.TBPF_NOPROGRESS)
        {
            return new(flag, 0, 0);
        }

        return total <= 0
            ? new(ProgressFlag.TBPF_NOPROGRESS, 0, 0)
            : new(flag, Math.Max(0, Math.Min(completed, total)), total);
    }

    /// <summary>Reads the result of asking Windows for the taskbar list.</summary>
    /// <param name="result">The HRESULT.</param>
    /// <returns><see langword="false"/> if Windows has no such taskbar interface.</returns>
    /// <exception cref="COMException">The result is any other failure.</exception>
    internal static bool HasTaskbarInterface(int result)
    {
        if (result == HRESULT.E_NOINTERFACE)
        {
            return false;
        }

        Marshal.ThrowExceptionForHR(result);
        return true;
    }

    /// <summary>Creates the taskbar list.</summary>
    /// <returns>The object, or <see langword="null"/> if it lacks the interface.</returns>
    private static ITaskbarList4? CreateTaskbarList()
    {
        var result = CoCreateInstance(in TaskbarListClass, IntPtr.Zero, ClassContextServer, in TaskbarListInterface, out var instance);
        return Wrap(result, instance);
    }

    /// <summary>Creates a COM object.</summary>
    /// <param name="classId">The class to create.</param>
    /// <param name="outer">The aggregating object, or zero.</param>
    /// <param name="context">Where the class can run.</param>
    /// <param name="interfaceId">The interface to return.</param>
    /// <param name="instance">Receives the interface pointer, which the caller releases.</param>
    /// <returns>An HRESULT.</returns>
    [LibraryImport(Libraries.Ole32, EntryPoint = "CoCreateInstance")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int CoCreateInstance(in Guid classId, IntPtr outer, uint context, in Guid interfaceId, out IntPtr instance);
}
