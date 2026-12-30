// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.StarAxes;

/// <summary>A star axis with polygonal rings.</summary>
[System.Diagnostics.DebuggerDisplay("PolygonalStarAxis: {LineStyle}")]
public partial class PolygonalStarAxis : ISpokedStarAxis
{
    /// <summary>The number of half turns in a full turn.</summary>
    private const double FullTurnMultiplier = 2.0;

    /// <summary>The divisor that places a corner half way through an interval.</summary>
    private const double HalfIntervalDivisor = 2.0;

    /// <summary>The radius of each ring as a share of the outer ring.</summary>
    private static readonly float[] RingShares = [0.25F, 0.5F, 1];

    /// <inheritdoc/>
    public virtual void Render(RenderPack rp, IAxes axes, double maxSpokeLength, int numSpokes, float rotationDegrees)
    {
        using var frame = StarAxisDrawing.OpenRingFrame(this, rp, axes, maxSpokeLength, numSpokes, rotationDegrees, out var maxRadius);
        var sweepAngle = (FullTurnMultiplier * Math.PI) / numSpokes;
        foreach (var share in RingShares)
        {
            double turned = 0;
            using SKPathBuilder builder = new();
            for (var i = 0; i < numSpokes; i++)
            {
                var theta = turned + (sweepAngle / HalfIntervalDivisor);
                var x = (float)(share * maxRadius * Math.Cos(theta));
                var y = (float)(share * maxRadius * Math.Sin(theta));
                if (i == 0)
                {
                    builder.MoveTo(x, y);
                }
                else
                {
                    builder.LineTo(x, y);
                }

                turned += sweepAngle;
            }

            builder.Close();

            using var path = builder.Detach();
            Drawing.DrawPath(rp.Canvas, rp.Paint, path, LineStyle);
        }
    }
}
