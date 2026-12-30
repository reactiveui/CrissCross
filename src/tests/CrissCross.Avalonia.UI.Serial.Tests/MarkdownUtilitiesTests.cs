// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextConversionEdgeFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>MarkdownUtilities</c>.</summary>
public sealed class MarkdownUtilitiesTests
{
    /// <summary>Checks Markdown that is empty or too deeply nested is not turned into markup.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task UnreadableMarkdown_IsReturnedUnchanged()
    {
        var deep = new string('>', TooDeep);

        await Assert.That(MarkdownUtilities.ToHtml(" ")).IsEmpty();
        await Assert.That(MarkdownUtilities.ToHtml(deep)).IsEqualTo(deep);
    }
}
