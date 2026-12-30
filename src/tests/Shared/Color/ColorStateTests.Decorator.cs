// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the decorators that show another color of a storage as its color.</summary>
public partial class ColorStateTests
{
    /// <summary>The second color decorator reads and writes the second color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SecondColorDecorator_ReadsAndWritesTheSecondColor()
    {
        var storage = new Storage();
        var decorator = new SecondColorDecorator(storage);
        var color = Red();

        decorator.ColorState = color;

        await Assert.That(storage.SecondColorState).IsEqualTo(color);
        await Assert.That(decorator.ColorState).IsEqualTo(color);
        await Assert.That(storage.HintColorState).IsEqualTo(default(ColorState));
    }

    /// <summary>The hint color decorator reads and writes the hint color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HintColorDecorator_ReadsAndWritesTheHintColor()
    {
        var storage = new Storage();
        var decorator = new HintColorDecorator(storage);
        var color = Red();

        decorator.ColorState = color;

        await Assert.That(storage.HintColorState).IsEqualTo(color);
        await Assert.That(decorator.ColorState).IsEqualTo(color);
        await Assert.That(storage.SecondColorState).IsEqualTo(default(ColorState));
    }

    /// <summary>Makes an opaque red.</summary>
    /// <returns>The color.</returns>
    private static ColorState Red()
    {
        ColorState color = default;
        color.SetARGB(1D, 1D, 0D, 0D);
        return color;
    }

    /// <summary>Holds a second color and a hint color.</summary>
    private sealed class Storage : ISecondColorStorage, IHintColorStateStorage
    {
        /// <inheritdoc/>
        public ColorState SecondColorState { get; set; }

        /// <inheritdoc/>
        public ColorState HintColorState { get; set; }
    }
}
