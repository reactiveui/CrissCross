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

/// <summary>Tests for <c>RichTextDocument</c>.</summary>
public sealed partial class RichTextDocumentTests
{
    /// <summary>Verifies that after one empty element is removed, a start tag of another name before an end tag is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EmptyFormattingElements_KeepAStartTagOfAnotherName()
    {
        var document = new RichTextDocument();
        document.SetText("z<i></i><u></b>x<EM></em>");

        document.Delete(0, 1);

        await Assert.That(document.PlainText).IsEqualTo("<u></b>x");
    }
}
