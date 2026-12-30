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

/// <summary>Tests for <c>RtfDocumentConverter</c>.</summary>
public sealed partial class RtfDocumentConverterTests
{
    /// <summary>Verifies a long font name is refused before it is copied to each run.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task LongFontName_IsRefused()
    {
        var rtf = $"{{\\rtf1{{\\fonttbl{{\\f0 {new string('a', Many)};}}}}{Repeat("{\\b a}", Many)}}}";

        await Assert.That(() => RtfDocumentConverter.ToHtml(rtf)).Throws<FormatException>();
    }
}
