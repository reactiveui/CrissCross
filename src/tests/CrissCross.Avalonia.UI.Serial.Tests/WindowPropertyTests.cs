// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Interactivity;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using ContextMenu = CrissCross.Reactive.Avalonia.UI.Controls.ContextMenu;
using Flyout = CrissCross.Reactive.Avalonia.UI.Controls.Flyout;
using MenuItem = CrissCross.Reactive.Avalonia.UI.Controls.MenuItem;
using ToolTip = CrissCross.Reactive.Avalonia.UI.Controls.ToolTip;
using Window = CrissCross.Reactive.Avalonia.UI.Controls.Window;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
using ContextMenu = CrissCross.Avalonia.UI.Controls.ContextMenu;
using Flyout = CrissCross.Avalonia.UI.Controls.Flyout;
using MenuItem = CrissCross.Avalonia.UI.Controls.MenuItem;
using ToolTip = CrissCross.Avalonia.UI.Controls.ToolTip;
using Window = CrissCross.Avalonia.UI.Controls.Window;
#endif
using static CrissCross.Avalonia.UI.Tests.SmallSurfacePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>Window</c>.</summary>
public sealed partial class WindowPropertyTests
{
    /// <summary>Checks a derived window keeps its own style key and still takes the window theme.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task DerivedWindow_TakesTheWindowTheme()
    {
        Gen.Char['a', 'z'].Array[0, 6].Sample(
            static letters =>
            {
                var window = new ExposedWindow { Title = new(letters), Content = new global::Avalonia.Controls.Border() };
                window.Show();
                global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
                var isThemed = window.Theme is not null && window.Key == typeof(ExposedWindow) && window.Title == new string(letters);
                window.Close();
                return isThemed;
            },
            iter: 10,
            threads: 1);

        await Assert.That(new ExposedWindow().Key).IsEqualTo(typeof(ExposedWindow));
    }
}
