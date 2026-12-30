// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#endif

/// <summary>The checks of <c>NotifyableColor</c> that need WinUI.</summary>
public sealed partial class NotifyableColorPropertyTests
{
    /// <summary>Verifies each property reads the stored channel at its scale, and a write of another value is stored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    /// <remarks>A write too close to the stored value to tell apart is dropped, so bound sliders do not echo each other.</remarks>
    [Test]
    public async Task Properties_ScaleTheStoredState() =>
        await Assert.That(static () =>
            Gen.Select(Gen.Int[0, Properties - 1], Unit, Unit, Unit, Unit, Drawn.Of).Sample(static (property, value, red, green, blue) =>
            {
                var holder = new ColorStateHolder { ColorState = State(1, red, green, blue) };
                using var color = new NotifyableColor(holder);
                var state = holder.ColorState;
                var scale = Scale(property);
                var scaled = value * scale;
                Store(ref state, property, scaled / scale);
                Write(color, property, scaled);
                return DoubleComparison.AreClose(Stored(holder.ColorState, property), Stored(state, property))
                    && DoubleComparison.AreClose(Read(color, property), Stored(holder.ColorState, property) * scale);
            })).ThrowsNothing();
}
