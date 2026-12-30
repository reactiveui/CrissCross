// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Windows.Threading;
using SkiaSharp;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>The rules that the WPF plot controls share.</summary>
public static class WpfPlotOperations
{
    /// <summary>Renders a multiplot over the whole of a canvas, in the units that the canvas draws in.</summary>
    /// <param name="multiplot">The plots to draw.</param>
    /// <param name="canvas">The canvas of the drawing surface.</param>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static void Paint(IMultiplot multiplot, SKCanvas canvas)
    {
        ArgumentExceptionHelper.ThrowIfNull(multiplot);
        ArgumentExceptionHelper.ThrowIfNull(canvas);

        // The local clip bounds are a pixel wider on each side than the surface. The device bounds are exact,
        // and the matrix of an element that scales its canvas turns them back into its own units.
        var device = canvas.DeviceClipBounds;
        var matrix = canvas.TotalMatrix;
        multiplot.Render(canvas, new(0, device.Width / matrix.ScaleX, device.Height / matrix.ScaleY, 0));
    }

    /// <summary>Creates the one redraw that callers on other threads queue on the thread of a control.</summary>
    /// <param name="dispatcher">The dispatcher of the control.</param>
    /// <param name="refresh">Redraws the control.</param>
    /// <returns>The pending redraw.</returns>
    internal static PendingRedraw CreateRedraw(Dispatcher dispatcher, Action refresh)
    {
        PendingRedraw? pending = null;
        pending = new(
            refresh,
            redraw =>
            {
                var operation = dispatcher.BeginInvoke(redraw);

                // A dropped redraw must not stop a later refresh from queuing again.
                operation.Aborted += (_, _) => pending!.Abandon();
                return operation.Status != DispatcherOperationStatus.Aborted;
            });
        return pending;
    }
}
