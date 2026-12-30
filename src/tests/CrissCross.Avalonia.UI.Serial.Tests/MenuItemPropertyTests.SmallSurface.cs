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

/// <summary>Tests for <c>MenuItem</c>.</summary>
public sealed partial class MenuItemPropertyTests
{
    /// <summary>Checks each menu type keeps what is put in it as its framework base does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task MenuTypes_AreTheirFrameworkControls()
    {
        Gen.Char['a', 'z'].Array[0, 6].Sample(
            static letters =>
            {
                var text = new string(letters);
                var menu = new ContextMenu();
                var item = new MenuItem { Header = text, Icon = text };
                _ = menu.Items.Add(item);
                var flyout = new Flyout { Content = text };
                var tip = new ToolTip { Text = text };
                global::Avalonia.Controls.ContextMenu asMenu = menu;
                global::Avalonia.Controls.Flyout asFlyout = flyout;
                return Every.One(
                    asMenu.Items is [var only] && ReferenceEquals(only, item),
                    item.GetValue(global::Avalonia.Controls.MenuItem.IconProperty) is string icon && icon == text,
                    Equals(asFlyout.Content, text),
                    tip.GetValue(ToolTip.TextProperty) == text);
            },
            threads: 1);

        await Assert.That(new MenuItem().Icon).IsNull();
    }
}
