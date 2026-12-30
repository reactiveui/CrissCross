// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using CrissCross.Tests;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the channels that <see cref="NotifyableColor"/> shows and the changes it reports.</summary>
public sealed partial class NotifyableColorPropertyTests
{
    /// <summary>The largest difference between a written and a read channel.</summary>
    private const double Error = 1e-6;

    /// <summary>The largest value of a red, green, blue or opacity channel.</summary>
    private const double Channel = 255D;

    /// <summary>The largest value of a saturation, brightness or lightness.</summary>
    private const double Percent = 100D;

    /// <summary>The largest hue that is not also zero.</summary>
    private const double Hue = 359D;

    /// <summary>Each channel reads back what was written, on its own scale, and lands in the stored color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Channels_ReadBackWhatWasWritten() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Select(ValidValues.Between(0D, Channel), ValidValues.Between(1D, Percent - 1D), ValidValues.Between(1D, Hue), Drawn.Of),
            static input =>
            {
                var (channel, percent, hue) = input;
                return Keeps(static (c, v) => c.A = v, static c => c.A, channel)
                    && Keeps(static (c, v) => c.RGB_R = v, static c => c.RGB_R, channel)
                    && Keeps(static (c, v) => c.RGB_G = v, static c => c.RGB_G, channel)
                    && Keeps(static (c, v) => c.RGB_B = v, static c => c.RGB_B, channel)
                    && Keeps(static (c, v) => c.HSV_H = v, static c => c.HSV_H, hue)
                    && Keeps(static (c, v) => c.HSV_S = v, static c => c.HSV_S, percent)
                    && Keeps(static (c, v) => c.HSV_V = v, static c => c.HSV_V, percent)
                    && Keeps(static (c, v) => c.HSL_H = v, static c => c.HSL_H, hue)
                    && Keeps(static (c, v) => c.HSL_S = v, static c => c.HSL_S, percent)
                    && Keeps(static (c, v) => c.HSL_L = v, static c => c.HSL_L, percent);
            })).IsGreaterThan(0);

    /// <summary>An update reports exactly the channels whose value differs from the old color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateEverything_ReportsTheChannelsThatChanged() =>
        await Assert.That(PropertyCheck.Holds(
                    Gen.Select(
                        Gen.Byte,
                        Gen.Byte,
                        static (firstValue, secondValue) => new OldAndNewRed(firstValue, secondValue)),
                    static input =>
            {
                var storage = new Storage();
                var color = new NotifyableColor(storage) { RGB_R = input.Old };
                var old = storage.ColorState;
                color.RGB_R = input.New;
                var shown = Read(color);
                storage.ColorState = old;
                var before = Read(color);
                color.RGB_R = input.New;

                var reported = new HashSet<string>(StringComparer.Ordinal);
                ((INotifyPropertyChanged)color).PropertyChanged += (_, e) => reported.Add(e.PropertyName!);
                color.UpdateEverything(old);

                var changed = 0;
                foreach (var (name, value) in before)
                {
                    if (Math.Abs(value - shown[name]) <= Error)
                    {
                        continue;
                    }

                    changed++;
                    if (!reported.Contains(name))
                    {
                        return false;
                    }
                }

                return reported.Count == changed;
            })).IsGreaterThan(0);

    /// <summary>Writes one channel of a new color and reads it back.</summary>
    /// <param name="write">Writes the channel.</param>
    /// <param name="read">Reads the channel.</param>
    /// <param name="value">The value.</param>
    /// <returns>True if the value came back.</returns>
    private static bool Keeps(Action<NotifyableColor, double> write, Func<NotifyableColor, double> read, double value)
    {
        var color = new NotifyableColor(new Storage());
        write(color, value);
        return Math.Abs(read(color) - value) <= Error;
    }

    /// <summary>Reads every channel by name.</summary>
    /// <param name="color">The color.</param>
    /// <returns>The values.</returns>
    private static Dictionary<string, double> Read(NotifyableColor color) => new(StringComparer.Ordinal)
    {
        [nameof(color.A)] = color.A,
        [nameof(color.RGB_R)] = color.RGB_R,
        [nameof(color.RGB_G)] = color.RGB_G,
        [nameof(color.RGB_B)] = color.RGB_B,
        [nameof(color.HSV_H)] = color.HSV_H,
        [nameof(color.HSV_S)] = color.HSV_S,
        [nameof(color.HSV_V)] = color.HSV_V,
        [nameof(color.HSL_H)] = color.HSL_H,
        [nameof(color.HSL_S)] = color.HSL_S,
        [nameof(color.HSL_L)] = color.HSL_L,
    };

    /// <summary>Holds a color for the test.</summary>
    private sealed class Storage : IColorStateStorage
    {
        /// <inheritdoc/>
        public ColorState ColorState { get; set; }
    }
}
