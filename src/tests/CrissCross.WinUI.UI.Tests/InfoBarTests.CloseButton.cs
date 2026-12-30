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

/// <summary>Checks <c>InfoBar</c>.</summary>
public sealed partial class InfoBarTests
{
    /// <summary>The close button of an information bar closes the bar.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task InfoBar_CloseButton_ClosesTheBar()
    {
        var shown = string.Empty;
        var bar = new Controls.InfoBar { IsOpen = true };
        var command = (System.Windows.Input.ICommand)bar.TemplateButtonCommand;
        command.Execute(null);
        shown = $"{bar.IsOpen}";

        await Assert.That(shown).IsEqualTo("False");
    }
}
