// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the <see cref="ObjectToStringConverter"/>.</summary>
public sealed class ObjectToStringConverterTests
{
    /// <summary>A value is shown as its text, and a missing one as nothing.</summary>
    /// <param name="value">The value.</param>
    /// <param name="expected">The expected text.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(DayOfWeek.Friday, "Friday")]
    [Arguments("text", "text")]
    [Arguments(5, "5")]
    [Arguments(null, "")]
    public async Task Convert_ShowsTheText(object? value, string expected) =>
        await Assert.That(new ObjectToStringConverter().Convert(value, typeof(string), string.Empty, string.Empty)).IsEqualTo(expected);

    /// <summary>The converter only reads, so the way back leaves the source alone.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ConvertBack_OfOneWayConverters_SetsNothing()
    {
        var seen = (new ObjectToStringConverter().ConvertBack("Sample", typeof(object), null!, string.Empty) == DependencyProperty.UnsetValue);

        await Assert.That(seen).IsTrue();
    }
}
