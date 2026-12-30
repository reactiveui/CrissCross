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

/// <summary>Checks <c>ItemCommand</c>.</summary>
public sealed partial class ItemCommandTests
{
    /// <summary>Clearing the command name of a button clears the command of the button.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ItemCommand_WithoutAName_ClearsTheCommand()
    {
        var button = new Button();
        ItemCommand.SetCommandName(button, "RemoveFilterCommand");
        button.Command = new Microsoft.UI.Xaml.Input.XamlUICommand();
        ItemCommand.SetCommandName(button, null);
        var cleared = (button.Command is null);

        await Assert.That(cleared).IsTrue();
    }
}
