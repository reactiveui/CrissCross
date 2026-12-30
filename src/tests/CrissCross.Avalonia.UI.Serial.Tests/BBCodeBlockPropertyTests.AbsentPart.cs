// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
using CrissCross.Reactive.Avalonia.UI.Storage;
using BarControl = CrissCross.Reactive.Avalonia.UI.Controls.AppBar;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.BBCode;
using CrissCross.Avalonia.UI.Storage;
using BarControl = CrissCross.Avalonia.UI.Controls.AppBar;
#endif
using static CrissCross.Avalonia.UI.Tests.AbsentPartPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>BBCodeBlock</c>.</summary>
public sealed partial class BBCodeBlockPropertyTests
{
    /// <summary>Checks a block whose inline list was taken away draws its text again, and an outside link with no listener changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task BBCodeBlock_RebuildsItsTextAndIgnoresUnheardLinks()
    {
        Gen.String[Gen.Char['a', 'z'], 1, AbsentPartPropertyFixtures.Samples].Sample(
            static text =>
            {
                var block = new BBCodeBlock { BBCode = text };
                var held = block.Inlines!.Count;
                block.Inlines = null;
                block.BBCode = $"{text}!";
                block.Navigate(new("https://example.com/", UriKind.Absolute));

                // A command link with no command still records what it was given.
                block.Navigate(new($"cmd:{text}", UriKind.Absolute));
                return block.Inlines!.Count == held && Equals(block.CommandParameter, text);
            },
            iter: AbsentPartPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new BBCodeBlock().BBCode).IsNullOrEmpty();
    }
}
