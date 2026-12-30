// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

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

/// <summary>Checks how <c>EnumValueMatch</c> compares a bound value with a parameter.</summary>
public sealed class EnumValueMatchTests
{
    /// <summary>Two values of the enum match exactly when they are the same value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Matches_AnyTwoValues_IsTheirEquality()
    {
        Gen.Select(Gen.Enum<DayOfWeek>(), Gen.Enum<DayOfWeek>(), Drawn.Of)
            .Sample(static (value, expected) => EnumValueMatch.Matches<DayOfWeek>(value, expected) == (value == expected));

        await Task.CompletedTask;
    }

    /// <summary>A bound value or a parameter of another type is named in the error.</summary>
    /// <param name="isValueWrong">Whether the bound value rather than the parameter has the wrong type.</param>
    /// <param name="name">The argument the message names.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, "value")]
    [Arguments(false, "parameter")]
    public async Task Matches_AnotherType_NamesTheArgument(bool isValueWrong, string name)
    {
        object? value = isValueWrong ? "Monday" : DayOfWeek.Monday;
        object? parameter = isValueWrong ? DayOfWeek.Monday : null;

        var thrown = await Assert.That(() => EnumValueMatch.Matches<DayOfWeek>(value, parameter)).Throws<ArgumentException>();

        await Assert.That(thrown!.Message.StartsWith(name, StringComparison.Ordinal)).IsTrue();
    }
}
