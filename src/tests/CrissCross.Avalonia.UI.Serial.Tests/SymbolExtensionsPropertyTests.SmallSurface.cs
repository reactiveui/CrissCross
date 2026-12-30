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

/// <summary>Tests for <c>SymbolExtensions</c>.</summary>
public sealed partial class SymbolExtensionsPropertyTests
{
    /// <summary>Checks a filled or regular symbol's text is the character of its code.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Symbols_AreTheCharactersOfTheirCodes()
    {
        Gen.Enum<SymbolFilled>().Where(static symbol => symbol != SymbolFilled.Empty).Sample(
            static symbol => char.ConvertToUtf32(symbol.GetString(), 0) == (int)symbol && symbol.Swap().Swap() == symbol,
            threads: 1);

        await Assert.That(SymbolFilled.Empty.GetString()).IsEmpty();
    }
}
