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

/// <summary>Tests for <c>DocxDocumentConverter</c>.</summary>
public sealed partial class DocxDocumentConverterTests
{
    /// <summary>Verifies many drawings of one picture are refused before the HTML that repeats it is built.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ManyDrawingsOfOnePicture_AreRefused()
    {
        var picture = $"data:image/png;base64,{Convert.ToBase64String(new byte[LargePictureBytes])}";
        var one = DocxDocumentConverter.ToDocx($"<p><img src=\"{picture}\"></p>");
        var data = RepeatDrawing(one, Drawings);

        await Assert.That(() => DocxDocumentConverter.ToHtml(data)).Throws<InvalidDataException>();
    }

    /// <summary>Verifies a part with more elements than are accepted is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task DocxWithMillionsOfElements_IsRefused()
    {
        var data = Package(Repeat("<w:p/>", new ControlResourceLimits().MaximumXmlElements));

        await Assert.That(() => DocxDocumentConverter.ToHtml(data)).Throws<InvalidDataException>();
    }

    /// <summary>Verifies deeply nested inline elements are refused rather than overflowing the stack.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task DocxWithDeepInlineElements_IsRefused()
    {
        var data = Package($"<w:p>{Repeat("<w:ins w:id=\"1\">", Many)}{Repeat("</w:ins>", Many)}</w:p>");

        await Assert.That(() => DocxDocumentConverter.ToHtml(data)).Throws<InvalidDataException>();
    }

    /// <summary>Verifies a long chain of styles is refused rather than overflowing the stack.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task DocxWithALongStyleChain_IsRefused()
    {
        var styles = new StringBuilder();
        for (var i = 0; i < Many; i++)
        {
            _ = styles.Append("<w:style w:type=\"paragraph\" w:styleId=\"s").Append(i).Append("\"><w:basedOn w:val=\"s").Append(i + 1).Append("\"/></w:style>");
        }

        var data = Package("<w:p><w:pPr><w:pStyle w:val=\"s0\"/></w:pPr><w:r><w:t>a</w:t></w:r></w:p>", styles.ToString());

        await Assert.That(() => DocxDocumentConverter.ToHtml(data)).Throws<InvalidDataException>();
    }
}
