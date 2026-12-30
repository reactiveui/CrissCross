// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.TableCaptionConversionPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RtfDocumentConverter</c>.</summary>
public sealed partial class RtfDocumentConverterPropertyTests
{
    /// <summary>Checks Rich Text keeps the caption, before the cells.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Rtf_KeepsTheCaption()
    {
        Documents.Sample(
            static document => IsKept(RtfDocumentConverter.ToHtml(RtfDocumentConverter.ToRtf(document.First)), document.Second),
            iter: Samples,
            threads: 1);

        await Assert.That(IsKept(RtfDocumentConverter.ToHtml(RtfDocumentConverter.ToRtf("<table><caption>Total</caption></table>")), "Total")).IsTrue();
    }
}
