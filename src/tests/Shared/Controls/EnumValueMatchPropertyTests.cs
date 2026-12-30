// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Extensions;
using Microsoft.UI.Xaml;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Extensions;
using Microsoft.UI.Xaml;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Extensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Extensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the rules of <c>EnumValueMatch</c>.</summary>
public sealed class EnumValueMatchPropertyTests
{
    /// <summary>Values match exactly when equal, and anything else is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Matches_IsEquality() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<DayOfWeek>(), Gen.Enum<DayOfWeek>(), Drawn.Of).Sample(static (value, parameter) =>
        {
            var refused = false;
            try
            {
                _ = EnumValueMatch.Matches<DayOfWeek>(value.ToString(), parameter);
            }
            catch (ArgumentException)
            {
                refused = true;
            }

            return refused && EnumValueMatch.Matches<DayOfWeek>(value, parameter) == (value == parameter);
        })).ThrowsNothing();
}
