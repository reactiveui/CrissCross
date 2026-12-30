// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using LibraryWindow = CrissCross.Reactive.WinUI.UI.Controls.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using LibraryWindow = CrissCross.WinUI.UI.Controls.Window;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the title and the root of a window.</summary>
public sealed partial class WindowPropertyTests
{
    /// <summary>A missing title shows as an empty one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_Null_IsShownAsEmpty()
    {
        var window = OpenedWindows.Track(new LibraryWindow { Title = "Before" });

        window.Title = null!;

        await Assert.That(window.Chrome.Title).IsEqualTo(string.Empty);
    }

    /// <summary>A window reaches its chrome as the control at its root.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Element_OfAWindowChrome_IsTheChrome()
    {
        var chrome = new WindowChrome();

        await Assert.That(((IWindowChrome)chrome).Element).IsSameReferenceAs(chrome);
    }
}
