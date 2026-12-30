// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Text;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxDocumentClipboardFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>HtmlClipboardUtilities</c>.</summary>
public sealed partial class HtmlClipboardUtilitiesTests
{
    /// <summary>Verifies clipboard offsets count UTF8 bytes rather than UTF16 characters.</summary>
    /// <returns>The assertion task.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ClipboardByteOffsetsSupportUnicodeWithoutFragmentMarkers()
    {
        const string fragment = "<p>\u65E5\u672C\u8A9E \U0001F600 caf\u00E9</p>"; // Japanese: nihongo, grinning face emoji
        const string prefix = "<html><body>\u00E9"; // e acute
        const string suffix = "</body></html>";
        var placeholder = string.Format(CultureInfo.InvariantCulture, HeaderFormat, 0, 0);
        var start = Encoding.UTF8.GetByteCount(placeholder + prefix);
        var end = start + Encoding.UTF8.GetByteCount(fragment);
        var payload = string.Format(CultureInfo.InvariantCulture, HeaderFormat, start, end) + prefix + fragment + suffix;
        await Assert.That(HtmlClipboardUtilities.ExtractFragment(payload)).IsEqualTo(fragment);
    }
}
