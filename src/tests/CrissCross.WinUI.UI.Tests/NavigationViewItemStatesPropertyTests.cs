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

/// <summary>Checks the rules of <c>NavigationViewItemStates</c>.</summary>
public sealed class NavigationViewItemStatesPropertyTests
{
    /// <summary>A disabled item shows nothing else, and the other states are named from their parts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetCommonState_NamesItsParts() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(static (enabled, active, over, pressed) =>
        {
            var pointer = string.Empty;
            if (pressed)
            {
                pointer = NavigationViewItemStates.Pressed;
            }
            else if (over)
            {
                pointer = NavigationViewItemStates.PointerOver;
            }

            var expected = $"{(active ? NavigationViewItemStates.Active : string.Empty)}{pointer}";
            if (!enabled)
            {
                expected = NavigationViewItemStates.Disabled;
            }
            else if (expected.Length == 0)
            {
                expected = NavigationViewItemStates.Normal;
            }

            return string.Equals(NavigationViewItemStates.GetCommonState(enabled, active, over, pressed), expected, StringComparison.Ordinal);
        })).ThrowsNothing();
}
