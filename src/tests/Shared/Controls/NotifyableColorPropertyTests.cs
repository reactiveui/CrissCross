// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>NotifyableColor</c>.</summary>
public sealed partial class NotifyableColorPropertyTests
{
    /// <summary>The scale of a channel.</summary>
    private const double Channel = byte.MaxValue;

    /// <summary>The scale of a percentage.</summary>
    private const double Percent = 100D;

    /// <summary>The number of properties.</summary>
    private const int Properties = 10;

    /// <summary>The channels of a generated color.</summary>
    private static readonly Gen<double> Unit = Gen.Double[0, 1];

    /// <summary>Verifies only the values that changed are announced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateEverything_AnnouncesTheChangedValues()
    {
        Gen.Select(Unit, Unit, Unit, Unit, Gen.Bool, Drawn.Of).Sample(static (alpha, red, green, blue, same) =>
        {
            var old = State(1, red, green, blue);
            var current = same ? old : State(alpha, blue, red, green);
            var holder = new ColorStateHolder { ColorState = current };
            using var color = new NotifyableColor(holder);
            List<string?> announced = [];
            color.PropertyChanged += (_, args) => announced.Add(args.PropertyName);
            color.UpdateEverything(old);
            var expected = 0;
            for (var property = 0; property < Properties; property++)
            {
                var changed = !DoubleComparison.AreClose(Stored(current, property), Stored(old, property));
                if (announced.Contains(Name(property)) != changed)
                {
                    return false;
                }

                expected += changed ? 1 : 0;
            }

            return announced.Count == expected;
        });
        await Task.CompletedTask;
    }

    /// <summary>Creates a state from alpha and color channels.</summary>
    /// <param name="alpha">The alpha.</param>
    /// <param name="red">The red channel.</param>
    /// <param name="green">The green channel.</param>
    /// <param name="blue">The blue channel.</param>
    /// <returns>The state.</returns>
    private static ColorState State(double alpha, double red, double green, double blue)
    {
        var state = default(ColorState);
        state.A = alpha;
        state.RGB_R = red;
        state.RGB_G = green;
        state.RGB_B = blue;
        return state;
    }

    /// <summary>Gets the scale of a property.</summary>
    /// <param name="property">The property number.</param>
    /// <returns>The scale.</returns>
    private static double Scale(int property) => Name(property) switch
    {
        nameof(NotifyableColor.HSV_H) or nameof(NotifyableColor.HSL_H) => 1,
        nameof(NotifyableColor.HSV_S) or nameof(NotifyableColor.HSV_V) or nameof(NotifyableColor.HSL_S)
            or nameof(NotifyableColor.HSL_L) => Percent,
        _ => Channel,
    };

    /// <summary>Gets the name of a property.</summary>
    /// <param name="property">The property number.</param>
    /// <returns>The name.</returns>
    private static string Name(int property)
    {
        string[] names =
        [
            nameof(NotifyableColor.A),
            nameof(NotifyableColor.RGB_R),
            nameof(NotifyableColor.RGB_G),
            nameof(NotifyableColor.RGB_B),
            nameof(NotifyableColor.HSV_H),
            nameof(NotifyableColor.HSV_S),
            nameof(NotifyableColor.HSV_V),
            nameof(NotifyableColor.HSL_H),
            nameof(NotifyableColor.HSL_S),
            nameof(NotifyableColor.HSL_L),
        ];
        return names[property];
    }

    /// <summary>Writes a value into a state, putting hues on their own range.</summary>
    /// <param name="state">The state.</param>
    /// <param name="property">The property number.</param>
    /// <param name="value">The unscaled value.</param>
    private static void Store(ref ColorState state, int property, double value)
    {
        switch (Name(property))
        {
            case nameof(NotifyableColor.A):
                {
                    state.A = value;
                    break;
                }

            case nameof(NotifyableColor.RGB_R):
                {
                    state.RGB_R = value;
                    break;
                }

            case nameof(NotifyableColor.RGB_G):
                {
                    state.RGB_G = value;
                    break;
                }

            case nameof(NotifyableColor.RGB_B):
                {
                    state.RGB_B = value;
                    break;
                }

            case nameof(NotifyableColor.HSV_H):
                {
                    state.HSV_H = value;
                    break;
                }

            case nameof(NotifyableColor.HSV_S):
                {
                    state.HSV_S = value;
                    break;
                }

            case nameof(NotifyableColor.HSV_V):
                {
                    state.HSV_V = value;
                    break;
                }

            case nameof(NotifyableColor.HSL_H):
                {
                    state.HSL_H = value;
                    break;
                }

            case nameof(NotifyableColor.HSL_S):
                {
                    state.HSL_S = value;
                    break;
                }

            default:
                {
                    state.HSL_L = value;
                    break;
                }
        }
    }

    /// <summary>Reads a stored value.</summary>
    /// <param name="state">The state.</param>
    /// <param name="property">The property number.</param>
    /// <returns>The unscaled value.</returns>
    private static double Stored(ColorState state, int property)
    {
        double[] values =
        [
            state.A, state.RGB_R, state.RGB_G, state.RGB_B, state.HSV_H,
            state.HSV_S, state.HSV_V, state.HSL_H, state.HSL_S, state.HSL_L,
        ];
        return values[property];
    }

    /// <summary>Writes a property of the color.</summary>
    /// <param name="color">The color.</param>
    /// <param name="property">The property number.</param>
    /// <param name="value">The scaled value.</param>
    private static void Write(NotifyableColor color, int property, double value)
    {
        Action<double>[] writers =
        [
            x => color.A = x,
            x => color.RGB_R = x,
            x => color.RGB_G = x,
            x => color.RGB_B = x,
            x => color.HSV_H = x,
            x => color.HSV_S = x,
            x => color.HSV_V = x,
            x => color.HSL_H = x,
            x => color.HSL_S = x,
            x => color.HSL_L = x,
        ];
        writers[property](value);
    }

    /// <summary>Reads a property of the color.</summary>
    /// <param name="color">The color.</param>
    /// <param name="property">The property number.</param>
    /// <returns>The scaled value.</returns>
    private static double Read(NotifyableColor color, int property)
    {
        double[] values =
        [
            color.A, color.RGB_R, color.RGB_G, color.RGB_B, color.HSV_H,
            color.HSV_S, color.HSV_V, color.HSL_H, color.HSL_S, color.HSL_L,
        ];
        return values[property];
    }
}
