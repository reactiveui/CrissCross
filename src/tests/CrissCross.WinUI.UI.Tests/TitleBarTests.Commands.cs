// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Core.Executors;

#if REACTIVE_SHIM
using LibraryTitleBar = CrissCross.Reactive.WinUI.UI.Controls.TitleBar;
using TitleBarButtonType = CrissCross.Reactive.WinUI.UI.Controls.TitleBarButtonType;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using LibraryTitleBar = CrissCross.WinUI.UI.Controls.TitleBar;
using TitleBarButtonType = CrissCross.WinUI.UI.Controls.TitleBarButtonType;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the button commands of <see cref="LibraryTitleBar"/>.</summary>
public sealed partial class TitleBarTests
{
    /// <summary>The window commands of a title bar that is in no window do nothing and raise their events.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateButtonCommand_WithoutAWindow_IsHarmless()
    {
        var bar = new LibraryTitleBar();
        var closed = 0;
        var maximized = 0;
        bar.CloseClicked += (_, _) => closed++;
        bar.MaximizeClicked += (_, _) => maximized++;
        var command = (System.Windows.Input.ICommand)bar.TemplateButtonCommand!;
        command.Execute(TitleBarButtonType.Minimize);
        command.Execute(TitleBarButtonType.Maximize);
        command.Execute(TitleBarButtonType.Close);
        var seen = $"{closed} {maximized}";

        await Assert.That(seen).IsEqualTo("1 1");
    }
}
