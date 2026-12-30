// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Describes a pair of axes and provides coordinate-to-pixel conversion operations.</summary>
public interface IAxes
{
    /// <summary>Gets or sets the central figure region where plottable data is displayed.</summary>
    PixelRect DataRect { get; set; }

    /// <summary>Gets or sets the horizontal axis used by this axis pair.</summary>
    IXAxis XAxis { get; set; }

    /// <summary>Gets or sets the vertical axis used by this axis pair.</summary>
    IYAxis YAxis { get; set; }

    /// <summary>Converts a coordinate rectangle to a pixel rectangle.</summary>
    /// <param name="rect">The coordinate rectangle to convert.</param>
    /// <returns>The corresponding pixel rectangle.</returns>
    PixelRect GetPixelRect(CoordinateRect rect);

    /// <summary>Converts a coordinate line to a pixel line.</summary>
    /// <param name="line">The coordinate line to convert.</param>
    /// <returns>The corresponding pixel line.</returns>
    PixelLine GetPixelLine(CoordinateLine line);

    /// <summary>Converts coordinates to a pixel position.</summary>
    /// <param name="coordinates">The coordinates to convert.</param>
    /// <returns>The corresponding pixel position.</returns>
    Pixel GetPixel(Coordinates coordinates);

    /// <summary>Converts a horizontal coordinate to a pixel position.</summary>
    /// <param name="coordinateX">The horizontal coordinate to convert.</param>
    /// <returns>The corresponding horizontal pixel position.</returns>
    float GetPixelX(double coordinateX);

    /// <summary>Converts a vertical coordinate to a pixel position.</summary>
    /// <param name="coordinateY">The vertical coordinate to convert.</param>
    /// <returns>The corresponding vertical pixel position.</returns>
    float GetPixelY(double coordinateY);

    /// <summary>Converts a pixel position to coordinates.</summary>
    /// <param name="pixel">The pixel position to convert.</param>
    /// <returns>The corresponding coordinates.</returns>
    Coordinates GetCoordinates(Pixel pixel);

    /// <summary>Converts a horizontal pixel position to a coordinate.</summary>
    /// <param name="pixel">The horizontal pixel position to convert.</param>
    /// <returns>The corresponding horizontal coordinate.</returns>
    double GetCoordinateX(float pixel);

    /// <summary>Converts a vertical pixel position to a coordinate.</summary>
    /// <param name="pixel">The vertical pixel position to convert.</param>
    /// <returns>The corresponding vertical coordinate.</returns>
    double GetCoordinateY(float pixel);
}
