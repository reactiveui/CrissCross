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

/// <summary>Tests for <c>BbCodeRenderer</c>.</summary>
public sealed class BbCodeRendererPropertyTests
{
    /// <summary>Checks a link with no label shows its address, and a text node with no text reads as empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task BBCodeBlock_NamesAnUnlabelledLinkByItsAddress()
    {
        Gen.Int[0, Samples].Sample(
            static number =>
            {
                var address = $"https://example.com/{number}";
                var block = new BBCodeBlock { BBCode = $"[url={address}][/url]" };
                foreach (var inline in (IEnumerable)((global::Avalonia.Controls.Documents.Span)block.Inlines![0]).Inlines)
                {
                    if (inline is global::Avalonia.Controls.Documents.InlineUIContainer { Child: global::Avalonia.Controls.Button button })
                    {
                        return (string?)button.Content == address;
                    }
                }

                return false;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new BbCodeNode((string)null!).GetText()).IsEmpty();
    }
}
