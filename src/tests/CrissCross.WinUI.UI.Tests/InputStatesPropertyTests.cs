// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Xml.Linq;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using FontIcon = Microsoft.UI.Xaml.Controls.FontIcon;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Image = Microsoft.UI.Xaml.Controls.Image;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using FontIcon = Microsoft.UI.Xaml.Controls.FontIcon;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Image = Microsoft.UI.Xaml.Controls.Image;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <c>InputStates</c>.</summary>
public sealed class InputStatesPropertyTests
{
    /// <summary>Disabled wins over focus, and focus over the pointer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetState_TakesTheStrongestState() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(static (enabled, focused, over) =>
        {
            string[] states = [enabled ? string.Empty : InputStates.Disabled, focused ? InputStates.Focused : string.Empty, over ? InputStates.PointerOver : string.Empty, InputStates.Normal];
            var expected = Array.Find(states, static state => state.Length > 0);
            return string.Equals(InputStates.GetState(enabled, focused, over), expected, StringComparison.Ordinal);
        })).ThrowsNothing();

    /// <summary>An enabled control keeps its own state, and a disabled one shows the disabled state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetEnabledState_KeepsTheStateOfAnEnabledControl() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.String, Drawn.Of).Sample(static (enabled, state) =>
            string.Equals(InputStates.GetEnabledState(enabled, state), enabled ? state : InputStates.Disabled, StringComparison.Ordinal)))
            .ThrowsNothing();
}
