// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Windows.Input;
using Avalonia;
using Avalonia.Input;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using static CrissCross.Avalonia.UI.Tests.LinkAndValuePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>BBCodeBlock</c>.</summary>
public sealed partial class BBCodeBlockPropertyTests
{
    /// <summary>Checks a BBCode link runs the command, asks to open a web address, or does nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task BbCodeLink_GoesWhereItsSchemeSays()
    {
        var address = Gen.OneOf(
            Gen.Const("cmd:run"),
            Gen.Const("cmd:"),
            Gen.Const("http://example.org/"),
            Gen.Const("https://example.org/"),
            Gen.Const("mailto:someone@example.org"),
            Gen.Const("ftp://example.org/"));

        Gen.Select(address, Gen.Bool, Gen.Bool, Drawn.Of).Sample(Follows, threads: 1);

        await Assert.That(static () => new BBCodeBlock().Navigate(null!)).Throws<ArgumentNullException>();
    }
}
