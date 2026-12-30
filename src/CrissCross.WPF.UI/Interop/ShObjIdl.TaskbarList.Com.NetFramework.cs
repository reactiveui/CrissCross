// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NETFRAMEWORK
using System.Runtime.InteropServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Interop;
#else
namespace CrissCross.WPF.UI.Interop;
#endif

/// <content>The taskbar list through its method table, as the .NET Framework cannot run generated COM.</content>
[ExcludeFromCodeCoverage]
internal static partial class ShObjIdl
{
    /// <summary>The interface asked for, <c>IID_ITaskbarList3</c>.</summary>
    private static readonly Guid TaskbarListInterface = new("EA1AFB91-9E28-4B86-90E9-9E9F8A5EEFAF");

    /// <summary>The methods of the taskbar list that this library calls.</summary>
    internal interface ITaskbarList4
    {
        /// <summary>Initializes the taskbar list. Call this before any other method.</summary>
        void HrInit();

        /// <summary>Updates the amount completed on a window's progress bar.</summary>
        /// <param name="window">The window with the progress bar.</param>
        /// <param name="completed">The number of units completed.</param>
        /// <param name="total">The total number of units.</param>
        void SetProgressValue(IntPtr window, ulong completed, ulong total);

        /// <summary>Changes the display state of a window's progress bar.</summary>
        /// <param name="window">The window with the progress bar.</param>
        /// <param name="flag">The display state.</param>
        void SetProgressState(IntPtr window, ProgressFlag flag);
    }

    /// <summary>Wraps the object the shell created.</summary>
    /// <param name="result">The result of creating it.</param>
    /// <param name="instance">The native object, whose reference the list takes over.</param>
    /// <returns>The list, or null when the shell has no such interface.</returns>
    internal static ITaskbarList4? Wrap(int result, IntPtr instance) =>
        HasTaskbarInterface(result) ? new TaskbarListPointer(instance) : null;

    /// <summary>Releases the COM object.</summary>
    /// <param name="taskbarList">The object.</param>
    private static void Release(ITaskbarList4 taskbarList) => ((TaskbarListPointer)taskbarList).Release();

    /// <summary>Calls an <c>ITaskbarList3</c> object through its method table. Failures are ignored, as on modern .NET.</summary>
    /// <param name="pointer">The interface pointer, with a reference this object releases.</param>
    private sealed unsafe class TaskbarListPointer(IntPtr pointer) : ITaskbarList4
    {
        /// <summary>The position of <c>HrInit</c> in the method table.</summary>
        private const int HrInitSlot = 3;

        /// <summary>The position of <c>SetProgressValue</c> in the method table.</summary>
        private const int SetProgressValueSlot = 9;

        /// <summary>The position of <c>SetProgressState</c> in the method table.</summary>
        private const int SetProgressStateSlot = 10;

        /// <inheritdoc/>
        public void HrInit() =>
            _ = ((delegate* unmanaged[Stdcall]<IntPtr, int>)Method(HrInitSlot))(pointer);

        /// <inheritdoc/>
        public void SetProgressValue(IntPtr window, ulong completed, ulong total) =>
            _ = ((delegate* unmanaged[Stdcall]<IntPtr, IntPtr, ulong, ulong, int>)Method(SetProgressValueSlot))(pointer, window, completed, total);

        /// <inheritdoc/>
        public void SetProgressState(IntPtr window, ProgressFlag flag) =>
            _ = ((delegate* unmanaged[Stdcall]<IntPtr, IntPtr, int, int>)Method(SetProgressStateSlot))(pointer, window, (int)flag);

        /// <summary>Releases the reference.</summary>
        internal void Release() => _ = Marshal.Release(pointer);

        /// <summary>Reads an entry of the method table.</summary>
        /// <param name="slot">The position.</param>
        /// <returns>The address of the method.</returns>
        private IntPtr Method(int slot) => (*(IntPtr**)pointer)[slot];
    }
}
#endif
