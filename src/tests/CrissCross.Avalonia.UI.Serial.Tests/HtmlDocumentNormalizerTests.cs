// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO.Compression;
using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.BBCode;
#endif
using static CrissCross.Avalonia.UI.Tests.HostileDocumentFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>HtmlDocumentNormalizer</c>.</summary>
public sealed class HtmlDocumentNormalizerTests
{
    /// <summary>Verifies large stylesheets are refused before they are copied to each element.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task LargeStylesheet_IsRefused()
    {
        var html = $"<style>p{{{Repeat("color:red;", Many)}}}</style>{Repeat("<p>a</p>", HugeSpan)}";

        await Assert.That(() => HtmlDocumentNormalizer.Normalize(html)).Throws<InvalidDataException>();
    }
}
