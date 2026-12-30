// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NETFRAMEWORK
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Interop;
#else
namespace CrissCross.WPF.UI.Interop;
#endif

/// <content>The taskbar list through generated COM wrappers.</content>
internal static partial class ShObjIdl
{
    /// <summary>The interface asked for.</summary>
    private static readonly Guid TaskbarListInterface = typeof(ITaskbarList4).GUID;

    /// <summary>Makes the managed wrappers of COM objects.</summary>
    private static readonly StrategyBasedComWrappers Wrappers = new();

    /// <summary>
    /// The taskbar list interface. COM finds a method by its position, so every method of ITaskbarList4 stays, in the
    /// order of <c>ShObjIdl_core.h</c>. A method that nothing calls takes its pointers and flags as plain values.
    /// </summary>
    [GeneratedComInterface]
    [Guid("c43dc798-95d1-4bea-9030-bb99e2983a1a")]
    internal partial interface ITaskbarList4
    {
        /// <summary>Initializes the taskbar list. Call this before any other method.</summary>
        [PreserveSig]
        void HrInit();

        /// <summary>Adds a window to the taskbar.</summary>
        /// <param name="window">The window to add.</param>
        [PreserveSig]
        void AddTab(IntPtr window);

        /// <summary>Removes a window's item from the taskbar.</summary>
        /// <param name="window">The window to remove.</param>
        [PreserveSig]
        void DeleteTab(IntPtr window);

        /// <summary>Shows a window's taskbar item as active.</summary>
        /// <param name="window">The window to highlight.</param>
        [PreserveSig]
        void ActivateTab(IntPtr window);

        /// <summary>Marks a taskbar item as active without changing how it looks.</summary>
        /// <param name="window">The window to mark.</param>
        [PreserveSig]
        void SetActiveAlt(IntPtr window);

        /// <summary>Tells the taskbar whether the window fills the screen.</summary>
        /// <param name="window">The window that changed.</param>
        /// <param name="fullScreen">Whether it fills the screen.</param>
        [PreserveSig]
        void MarkFullscreenWindow(IntPtr window, [MarshalAs(UnmanagedType.Bool)] bool fullScreen);

        /// <summary>Updates the amount completed on a window's progress bar.</summary>
        /// <param name="window">The window with the progress bar.</param>
        /// <param name="completed">The number of units completed.</param>
        /// <param name="total">The total number of units.</param>
        [PreserveSig]
        void SetProgressValue(IntPtr window, ulong completed, ulong total);

        /// <summary>Changes the display state of a window's progress bar.</summary>
        /// <param name="window">The window with the progress bar.</param>
        /// <param name="flag">The display state.</param>
        [PreserveSig]
        void SetProgressState(IntPtr window, ProgressFlag flag);

        /// <summary>Registers a tab window with its parent's taskbar group.</summary>
        /// <param name="tab">The tab window.</param>
        /// <param name="main">The parent window.</param>
        [PreserveSig]
        void RegisterTab(IntPtr tab, IntPtr main);

        /// <summary>Removes a registered tab.</summary>
        /// <param name="tab">The tab window.</param>
        [PreserveSig]
        void UnregisterTab(IntPtr tab);

        /// <summary>Moves a tab thumbnail within its group.</summary>
        /// <param name="tab">The tab to move.</param>
        /// <param name="insertBefore">The tab to place it before, or zero for last.</param>
        [PreserveSig]
        void SetTabOrder(IntPtr tab, IntPtr insertBefore);

        /// <summary>Tells the taskbar which tab is active.</summary>
        /// <param name="tab">The active tab, or zero.</param>
        /// <param name="main">The application's main window.</param>
        /// <param name="reserved">Zero.</param>
        [PreserveSig]
        void SetTabActive(IntPtr tab, IntPtr main, uint reserved);

        /// <summary>Adds the buttons of a thumbnail toolbar.</summary>
        /// <param name="window">The window that gets the toolbar.</param>
        /// <param name="count">The number of buttons.</param>
        /// <param name="buttons">The address of the THUMBBUTTON array.</param>
        /// <returns>An HRESULT.</returns>
        [PreserveSig]
        int ThumbBarAddButtons(IntPtr window, uint count, IntPtr buttons);

        /// <summary>Updates the buttons of a thumbnail toolbar.</summary>
        /// <param name="window">The window with the toolbar.</param>
        /// <param name="count">The number of buttons.</param>
        /// <param name="buttons">The address of the THUMBBUTTON array.</param>
        /// <returns>An HRESULT.</returns>
        [PreserveSig]
        int ThumbBarUpdateButtons(IntPtr window, uint count, IntPtr buttons);

        /// <summary>Sets the image list of a thumbnail toolbar.</summary>
        /// <param name="window">The window with the toolbar.</param>
        /// <param name="imageList">The image list.</param>
        [PreserveSig]
        void ThumbBarSetImageList(IntPtr window, IntPtr imageList);

        /// <summary>Sets or clears the icon over a taskbar button.</summary>
        /// <param name="window">The window of the button.</param>
        /// <param name="icon">The icon, or zero.</param>
        /// <param name="description">The accessible description of the icon.</param>
        [PreserveSig]
        void SetOverlayIcon(IntPtr window, IntPtr icon, [MarshalAs(UnmanagedType.LPWStr)] string description);

        /// <summary>Sets the tooltip of a taskbar thumbnail.</summary>
        /// <param name="window">The window of the thumbnail.</param>
        /// <param name="tip">The tooltip text.</param>
        [PreserveSig]
        void SetThumbnailTooltip(IntPtr window, [MarshalAs(UnmanagedType.LPWStr)] string tip);

        /// <summary>Limits a taskbar thumbnail to part of the client area.</summary>
        /// <param name="window">The window of the thumbnail.</param>
        /// <param name="clip">The address of a rectangle, or zero.</param>
        [PreserveSig]
        void SetThumbnailClip(IntPtr window, IntPtr clip);

        /// <summary>Chooses the sources of a tab's thumbnail and live preview.</summary>
        /// <param name="tab">The tab window.</param>
        /// <param name="flags">The STPFLAG values.</param>
        void SetTabProperties(IntPtr tab, int flags);
    }

    /// <summary>Wraps the object the shell created.</summary>
    /// <param name="result">The result of creating it.</param>
    /// <param name="instance">The native object.</param>
    /// <returns>The list, or null when the shell has no such interface.</returns>
    internal static ITaskbarList4? Wrap(int result, IntPtr instance)
    {
        if (!HasTaskbarInterface(result))
        {
            return null;
        }

        try
        {
            return (ITaskbarList4)Wrappers.GetOrCreateObjectForComInstance(instance, CreateObjectFlags.UniqueInstance);
        }
        finally
        {
            // The wrapper holds its own reference.
            _ = Marshal.Release(instance);
        }
    }

    /// <summary>Releases the COM object without waiting for the garbage collector.</summary>
    /// <param name="taskbarList">The object.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Release(ITaskbarList4 taskbarList) => ((ComObject)(object)taskbarList).FinalRelease();
}
#endif
