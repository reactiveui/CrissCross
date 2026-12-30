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

/// <summary>Tests for <c>RichTextClipboardImages</c>.</summary>
public sealed partial class RichTextClipboardImagesTests
{
    /// <summary>Verifies a picture that names a device without an end is not read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [RunOn(TUnit.Core.Enums.OS.Linux | TUnit.Core.Enums.OS.MacOS)]
    public async Task DevicePath_IsNotReadAsAPicture()
    {
        await Assert.That(new FormattedTextPresenter().LoadUncachedImage("/dev/zero")).IsNull();
        await Assert.That(await RichTextClipboardImages.EmbedLocalImagesAsync("<img src=\"/dev/zero.png\">", CancellationToken.None)).Contains("/dev/zero.png");
    }
}
