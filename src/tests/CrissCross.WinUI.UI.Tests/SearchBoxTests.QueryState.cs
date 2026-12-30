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

/// <summary>Checks <c>SearchBox</c>.</summary>
public sealed class SearchBoxTests
{
    /// <summary>A search state fills the result line of a search box, and no state empties it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SearchBox_ShowsTheResultsOfItsState()
    {
        var shown = string.Empty;
        var box = new SearchBox { QueryState = new(resultCount: 1) };
        var filled = box.ResultSummary;
        box.QueryState = null;
        shown = $"{filled}|{box.ResultSummary}";

        await Assert.That(shown).IsEqualTo("1 result|");
    }
}
