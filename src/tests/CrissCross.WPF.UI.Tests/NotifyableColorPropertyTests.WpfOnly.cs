// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;

#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>The checks of <c>NotifyableColor</c> that need WPF.</summary>
public sealed partial class NotifyableColorPropertyTests
{
    /// <summary>Verifies each property reads the stored state on its own scale and writes back to it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_ScaleTheStoredState()
    {
        Gen.Select(Gen.Int[0, Properties - 1], Unit, Unit, Unit, Unit, Drawn.Of).Sample(static (property, value, red, green, blue) =>
        {
            var holder = new ColorStateHolder { ColorState = State(1, red, green, blue) };
            using var color = new NotifyableColor(holder);
            var state = holder.ColorState;
            var scale = Scale(property);
            var scaled = value * scale;
            Store(ref state, property, scaled / scale);
            Write(color, property, scaled);

            // A component that is already there within rounding is not written, so the two can differ by that much.
            const double Rounding = 1e-6;
            return Math.Abs(Stored(holder.ColorState, property) - Stored(state, property)) < Rounding
                && Math.Abs(Read(color, property) - (Stored(state, property) * scale)) < Rounding;
        });
        await Task.CompletedTask;
    }
}
