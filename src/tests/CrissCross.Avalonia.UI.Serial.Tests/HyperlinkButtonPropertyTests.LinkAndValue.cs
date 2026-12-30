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

/// <summary>Tests for <c>HyperlinkButton</c>.</summary>
public sealed partial class HyperlinkButtonPropertyTests
{
    /// <summary>Checks a link button opens only an absolute address, and swallows a failure to open it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task LinkButton_OpensOnlyAnAbsoluteAddress()
    {
        var address = Gen.OneOf(
            Gen.Const(string.Empty),
            Gen.Const("https://example.org/a"),
            Gen.Const("mailto:someone@example.org"),
            Gen.Const("not an address"));

        Gen.Select(address, Gen.Bool, Drawn.Of).Sample(Opens, threads: 1);

        await Assert.That(Opens("https://example.org/", false)).IsTrue();
    }
}
