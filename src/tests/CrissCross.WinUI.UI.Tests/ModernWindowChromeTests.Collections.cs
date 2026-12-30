// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Button = Microsoft.UI.Xaml.Controls.Button;
using InfoBar = CrissCross.Reactive.WinUI.UI.Controls.InfoBar;
using NumberBox = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;
using PersonPicture = CrissCross.Reactive.WinUI.UI.Controls.PersonPicture;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Button = Microsoft.UI.Xaml.Controls.Button;
using InfoBar = CrissCross.WinUI.UI.Controls.InfoBar;
using NumberBox = CrissCross.WinUI.UI.Controls.NumberBox;
using PersonPicture = CrissCross.WinUI.UI.Controls.PersonPicture;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ModernWindowChrome</c>.</summary>
public sealed partial class ModernWindowChromeTests
{
    /// <summary>Each window chrome has its own collections.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ModernWindowChrome_HasItsOwnCollections()
    {
        var first = new ModernWindowChrome();
        var second = new ModernWindowChrome();
        first.AppBarLeft.Add(new Microsoft.UI.Xaml.Controls.Grid());
        var own = (first.AppBarLeft.Count == 1 && second.AppBarLeft.Count == 0 && !ReferenceEquals(first.MainMenu, second.MainMenu));

        await Assert.That(own).IsTrue();
    }
}
