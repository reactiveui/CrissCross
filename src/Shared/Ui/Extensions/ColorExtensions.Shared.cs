// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Extensions;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Extensions;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Extensions;
#else
namespace CrissCross.WPF.UI.Extensions;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public static partial class ColorExtensions
{
    /// <summary>Maximum <see cref="byte"/> size with the current <see cref="float"/> precision.</summary>
    private const float ByteMax = (float)byte.MaxValue;

    /// <summary>Provides the maximum percentage value.</summary>
    private const float MaximumPercentage = 100F;

    /// <summary>Provides the angle of a complete hue rotation in degrees.</summary>
    private const float FullHueAngle = 360F;

    /// <summary>Provides the angle of one hue sector in degrees.</summary>
    private const float HueSectorAngle = 60F;

    /// <summary>Provides the number of hue sectors.</summary>
    private const float HueSectorCount = 6F;

    /// <summary>Provides the green hue-sector offset.</summary>
    private const float GreenHueOffset = 2F;

    /// <summary>Provides the blue hue-sector offset.</summary>
    private const float BlueHueOffset = 4F;

    /// <summary>Provides one third of a normalized hue rotation.</summary>
    private const float OneThirdHue = 1F / 3F;

    /// <summary>Provides two thirds of a normalized hue rotation.</summary>
    private const float TwoThirdsHue = 2F / 3F;

    /// <summary>Provides the divisor used to average minimum and maximum channels.</summary>
    private const float LightnessAverageDivisor = 2F;

    /// <summary>Provides the midpoint of a normalized channel.</summary>
    private const float NormalizedMidpoint = 0.5F;

    /// <summary>Provides the tolerance used to compare color-channel values.</summary>
    private const float ColorComparisonTolerance = 0.01F;

    /// <summary>Provides the offset used to round normalized channels to byte values.</summary>
    private const float ChannelRoundingOffset = 0.5F;

    /// <summary>Provides the scale used to test the upper HSL segment.</summary>
    private const float HslUpperSegmentScale = 3F;

    /// <summary>Provides the boundary used to test the upper HSL segment.</summary>
    private const float HslUpperSegmentBoundary = 2F;

    /// <summary>Provides the blue HSV sector index.</summary>
    private const int BlueHueSector = 2;

    /// <summary>Provides the magenta HSV sector index.</summary>
    private const int MagentaHueSector = 3;

    /// <summary>Provides the red HSV sector index.</summary>
    private const int RedHueSector = 4;

    /// <summary>Rounds a normalized channel to a byte-range integer.</summary>
    /// <param name="channel">The normalized channel.</param>
    /// <returns>The byte-range channel.</returns>
    private static int ToHsvChannel(float channel) => (int)((channel * ByteMax) + ChannelRoundingOffset);

    /// <summary>Clamps a number to the normal percentage range.</summary>
    /// <param name="value">The proposed percentage.</param>
    /// <returns>0 below the range, 100 above the range, or the original value otherwise.</returns>
    private static float ToPercentage(float value) =>
        value switch
        {
            > MaximumPercentage => MaximumPercentage,
            < 0F => 0F,
            _ => value,
        };
}
