// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Markup;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Markup;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a title bar button given a type there is none of.</summary>
public sealed class TitleBarButtonTypeTests
{
    /// <summary>A number that names no button type.</summary>
    private const int Unknown = 99;

    /// <summary>Verifies the button keeps the number and hands it to its command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ButtonType_OfNoType_IsKept()
    {
        var button = new TitleBarButton { ButtonType = (TitleBarButtonType)Unknown };
        await Assert.That(((int)button.ButtonType == Unknown && Equals(button.CommandParameter, button.ButtonType))).IsTrue();
    }
}
