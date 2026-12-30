// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.BBCode;
#endif
using static CrissCross.Avalonia.UI.Tests.AvaloniaBBCodeBlockFixtures;
using AvaloniaButton = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>BbCodeParser</c>.</summary>
public sealed partial class BbCodeParserTests
{
    /// <summary>Verifies closing the current scope preserves the synthetic document root.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Parser_WhenClosingCurrentScope_PreservesDocumentRoot()
    {
        var document = new BbCodeParser("[b]bold[/b], [i]italic[/i]").Parse();

        await Assert.That(document.Name).IsEqualTo("root");
        await Assert.That(document.GetText()).IsEqualTo("bold, italic");
        await Assert.That(document.Children.Count).IsEqualTo(ExpectedDocumentChildCount);
    }
}
