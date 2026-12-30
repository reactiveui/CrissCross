// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>Finds the area of a canvas that a figure fills.</summary>
internal static class CanvasClip
{
    /// <summary>
    /// Gets the clip area of a canvas in the coordinates it draws in. The device clip is mapped back through the
    /// transform, because <see cref="SKCanvas.LocalClipBounds"/> is a pixel wider on every side.
    /// </summary>
    /// <param name="canvas">The canvas.</param>
    /// <returns>The area, which is empty when the transform cannot be reversed.</returns>
    internal static PixelRect InCanvasUnits(SKCanvas canvas)
    {
        var bounds = canvas.TotalMatrix.TryInvert(out var toLocal) ? toLocal.MapRect(canvas.DeviceClipBounds) : SKRect.Empty;
        return bounds.ToPixelRect();
    }
}
