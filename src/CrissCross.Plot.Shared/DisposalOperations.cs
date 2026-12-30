// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif PLOT_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#elif PLOT_WINUI
namespace CrissCross.WinUI.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>The disposal rules the chart classes share.</summary>
public static class DisposalOperations
{
    /// <summary>Releases the managed resources of an object, unless only unmanaged ones are being released.</summary>
    /// <typeparam name="TOwner">The type that owns the resources.</typeparam>
    /// <param name="owner">The object being disposed.</param>
    /// <param name="disposing">The argument of the object's <c>Dispose(bool)</c>. Nothing happens when false.</param>
    /// <param name="release">Releases the managed resources of <paramref name="owner"/>.</param>
    public static void ReleaseManaged<TOwner>(TOwner owner, bool disposing, Action<TOwner> release)
        where TOwner : class
    {
        ArgumentExceptionHelper.ThrowIfNull(owner);
        ArgumentExceptionHelper.ThrowIfNull(release);
        if (!disposing)
        {
            return;
        }

        release(owner);
    }

    /// <summary>Disposes a resource that an object may not hold.</summary>
    /// <param name="resource">The resource, or <see langword="null"/> when there is none.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void Release(IDisposable? resource) => resource?.Dispose();
}
