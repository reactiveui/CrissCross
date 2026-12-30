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

/// <summary>Checks <c>NumberBox</c>.</summary>
public sealed partial class NumberBoxTests
{
    /// <summary>Stepping an empty number box starts at zero.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task NumberBox_StepOfAnEmptyBox_StartsAtZero()
    {
        var shown = string.Empty;
        var box = new Controls.NumberBox { Value = null };
        ((System.Windows.Input.ICommand)box.TemplateButtonCommand).Execute("increment");
        shown = $"{box.Value - box.SmallChange}";

        await Assert.That(shown).IsEqualTo("0");
    }
}
