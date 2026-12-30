// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;
using Windows.Foundation;
using Windows.Graphics;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Hardware;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Hardware;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <c>NumberBoxInput</c>.</summary>
public sealed class NumberBoxInputPropertyTests
{
    /// <summary>A number is brought to the nearest end of its range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Limit_StaysInTheRange() =>
        await Assert.That(static () => Gen.Select(Gen.Int[-100, 100], Gen.Int[-50, 0], Gen.Int[0, 50], Drawn.Of).Sample(static (value, minimum, maximum) =>
            Equals(NumberBoxInput.Limit(value, minimum, maximum), (double?)Math.Clamp(value, minimum, maximum))
            && NumberBoxInput.Limit(null, minimum, maximum) is null)).ThrowsNothing();
}
