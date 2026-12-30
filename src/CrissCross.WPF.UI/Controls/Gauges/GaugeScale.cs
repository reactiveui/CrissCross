// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Works out where the ticks of a gauge dial go.</summary>
internal static class GaugeScale
{
    /// <summary>The difference in degrees below which two angles are the same place.</summary>
    private const double AngleTolerance = 1e-9;

    /// <summary>Lists the ticks of a dial one at a time, each major tick before the minor ticks that follow it.</summary>
    /// <param name="settings">The scale.</param>
    /// <returns>No more ticks than the settings allow, whatever their other values.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The precision is not between zero and fifteen.</exception>
    internal static IEnumerable<GaugeTick> Ticks(GaugeScaleSettings settings)
    {
        var majorAngle = settings.SweepAngle / settings.MajorDivisions;
        var majorValue = Math.Round((settings.Maximum - settings.Minimum) / settings.MajorDivisions, settings.Precision);
        var maximum = Math.Round(settings.Maximum, settings.Precision);
        var end = settings.StartAngle + settings.SweepAngle;
        var value = settings.Minimum;
        var left = settings.MostTicks;

        // Each angle is worked out from its index, so that rounding cannot build up and drop the last tick.
        var angle = settings.StartAngle;
        for (var index = 1; angle <= end + AngleTolerance && left > 0; index++)
        {
            value = Math.Round(value, settings.Precision);
            if (value > maximum)
            {
                yield break;
            }

            left--;
            yield return new(angle, true, value);
            value += majorValue;

            var minorAngle = majorAngle / settings.MinorDivisions;
            if (angle < end - AngleTolerance && Math.Round(value, settings.Precision) <= maximum && angle + minorAngle > angle)
            {
                var last = angle + majorAngle - AngleTolerance;
                for (var part = 1; left > 0 && angle + (part * minorAngle) < last; part++)
                {
                    left--;
                    yield return new(angle + (part * minorAngle), false, 0);
                }
            }

            // A division that does not move along the sweep would draw in the same place for ever.
            if (!(angle + majorAngle > angle))
            {
                yield break;
            }

            angle = settings.StartAngle + (index * majorAngle);
        }
    }
}
