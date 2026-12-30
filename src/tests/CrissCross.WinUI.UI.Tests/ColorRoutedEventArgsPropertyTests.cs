// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>ColorRoutedEventArgs</c>.</summary>
public sealed class ColorRoutedEventArgsPropertyTests
{
    /// <summary>Verifies each property reads the argument the constructor was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_KeepsItsArguments() =>
        await Assert.That(await UiProperty.Sample(
            static () => 0,
            UiValues.AnyColor,
            static (_, value) =>
            {
                var made = new ColorRoutedEventArgs(value);
                return Equals(made.Color, value);
            })).IsTrue();
}
