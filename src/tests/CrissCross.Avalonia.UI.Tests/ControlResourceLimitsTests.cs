// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO.Compression;
using System.Text;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.BBCode;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the values of the limits, and that lifted depth limits cannot overflow the stack.</summary>
public sealed class ControlResourceLimitsTests
{
    /// <summary>The stack of the thread that reads deep content, which is the smallest a platform gives a main thread.</summary>
    private const int SmallStack = 1024 * 1024;

    /// <summary>The deepest content that is tried.</summary>
    private const int DeepestTried = 20_000;

    /// <summary>Each depth tried is larger than the one before by itself over this.</summary>
    private const int GrowthDivisor = 4;

    /// <summary>The namespace of a Word document.</summary>
    private const string Word = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

    /// <summary>Verifies the values that apply when an app sets nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Defaults_AreTheDocumentedValues()
    {
        const string Expected = "ControlResourceLimits { MaximumPackageBytes = 67108864, MaximumXmlPartBytes = 16777216, MaximumXmlElements = 500000, "
            + "MaximumXmlNestingDepth = 256, MaximumInlineNestingDepth = 128, MaximumStyleChainLength = 64, MaximumDrawings = 1000, "
            + "MaximumDocumentCharacters = 67108864, MaximumImageBytes = 10485760, MaximumImagePixels = 40000000, MaximumUndoSteps = 100, "
            + "MaximumUndoBytes = 67108864, MaximumTableCells = 100000, MaximumTableColumns = 1000, MaximumDocumentTableCells = 1000000, "
            + "MaximumHtmlNestingDepth = 256, MaximumStylesheetCharacters = 262144, MaximumStylesheetRules = 4096, "
            + "MaximumInlinedStyleCharacters = 8388608, MaximumRtfNestingDepth = 128, MaximumRtfTableDepth = 64, MaximumFontNameLength = 256, "
            + "MaximumFonts = 4096, MaximumPastedImages = 200, MaximumPastedImageBytes = 67108864, MaximumNestingDepth = 64, "
            + "MaximumTagLength = 2048, MaximumQueuedMessages = 50, MaximumSettingsFileBytes = 4194304, "
            + "MaximumGaugeTicks = 10000 }";

        await Assert.That(new ControlResourceLimits().ToString()).IsEqualTo(Expected);
    }

    /// <summary>Verifies no limit can be zero or negative.</summary>
    /// <param name="value">The value.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0)]
    [Arguments(-1)]
    [Arguments(int.MinValue)]
    public async Task Limits_MustBePositive(int value)
    {
        Func<object>[] setters =
        [
            () => new ControlResourceLimits { MaximumPackageBytes = value },
            () => new ControlResourceLimits { MaximumXmlPartBytes = value },
            () => new ControlResourceLimits { MaximumXmlElements = value },
            () => new ControlResourceLimits { MaximumXmlNestingDepth = value },
            () => new ControlResourceLimits { MaximumInlineNestingDepth = value },
            () => new ControlResourceLimits { MaximumStyleChainLength = value },
            () => new ControlResourceLimits { MaximumDrawings = value },
            () => new ControlResourceLimits { MaximumDocumentCharacters = value },
            () => new ControlResourceLimits { MaximumImageBytes = value },
            () => new ControlResourceLimits { MaximumImagePixels = value },
            () => new ControlResourceLimits { MaximumUndoSteps = value },
            () => new ControlResourceLimits { MaximumUndoBytes = value },
            () => new ControlResourceLimits { MaximumTableCells = value },
            () => new ControlResourceLimits { MaximumTableColumns = value },
            () => new ControlResourceLimits { MaximumDocumentTableCells = value },
            () => new ControlResourceLimits { MaximumHtmlNestingDepth = value },
            () => new ControlResourceLimits { MaximumStylesheetCharacters = value },
            () => new ControlResourceLimits { MaximumStylesheetRules = value },
            () => new ControlResourceLimits { MaximumInlinedStyleCharacters = value },
            () => new ControlResourceLimits { MaximumRtfNestingDepth = value },
            () => new ControlResourceLimits { MaximumRtfTableDepth = value },
            () => new ControlResourceLimits { MaximumFontNameLength = value },
            () => new ControlResourceLimits { MaximumFonts = value },
            () => new ControlResourceLimits { MaximumPastedImages = value },
            () => new ControlResourceLimits { MaximumPastedImageBytes = value },
            () => new ControlResourceLimits { MaximumNestingDepth = value },
            () => new ControlResourceLimits { MaximumTagLength = value },
            () => new ControlResourceLimits { MaximumQueuedMessages = value },
            () => new ControlResourceLimits { MaximumSettingsFileBytes = value },
        ];

        foreach (var setter in setters)
        {
            await Assert.That(setter).Throws<ArgumentOutOfRangeException>();
        }
    }

    /// <summary>Verifies deeply nested HTML with the depth limit lifted is read or refused, never overflowing the stack.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LiftedHtmlDepth_DoesNotOverflow() =>
        await Assert.That(await ReadDeeperAndDeeperAsync(static (depth, limits) =>
        {
            var html = $"{Repeat("<div><b>", depth)}a{Repeat("</b></div>", depth)}";
            _ = HtmlContentParser.Parse(html, limits);
            _ = HtmlTextProjection.Create(html, limits);
        })).IsTrue();

    /// <summary>Verifies deeply nested RTF with the depth limit lifted is read or refused, never overflowing the stack.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LiftedRtfDepth_DoesNotOverflow() =>
        await Assert.That(await ReadDeeperAndDeeperAsync(static (depth, limits) =>
            _ = RtfDocumentConverter.ToHtml($"{{\\rtf1 {Repeat("{\\b ", depth)}a{Repeat("}", depth)}}}", limits))).IsTrue();

    /// <summary>Verifies deeply nested DOCX content with the depth limits lifted is read or refused, never overflowing the stack.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LiftedDocxDepths_DoNotOverflow() =>
        await Assert.That(await ReadDeeperAndDeeperAsync(static (depth, limits) =>
            _ = DocxDocumentConverter.ToHtml(Package($"<w:p>{Repeat("<w:ins w:id=\"1\">", depth)}<w:r><w:t>a</w:t></w:r>{Repeat("</w:ins>", depth)}</w:p>"), limits))).IsTrue();

    /// <summary>Verifies a long chain of DOCX styles with the limit lifted is read or refused, never overflowing the stack.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LiftedStyleChain_DoesNotOverflow() =>
        await Assert.That(await ReadDeeperAndDeeperAsync(static (depth, limits) =>
        {
            var styles = new StringBuilder();
            for (var i = 0; i < depth; i++)
            {
                _ = styles.Append("<w:style w:type=\"paragraph\" w:styleId=\"s").Append(i).Append("\"><w:basedOn w:val=\"s").Append(i + 1).Append("\"/></w:style>");
            }

            _ = DocxDocumentConverter.ToHtml(Package("<w:p><w:pPr><w:pStyle w:val=\"s0\"/></w:pPr><w:r><w:t>a</w:t></w:r></w:p>", styles.ToString()), limits);
        })).IsTrue();

    /// <summary>Verifies deeply nested BBCode with the depth limit lifted is read without overflowing the stack.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LiftedBbCodeDepth_DoesNotOverflow() =>
        await Assert.That(await ReadDeeperAndDeeperAsync(static (depth, limits) =>
            _ = new BbCodeParser($"{Repeat("[b]", depth)}a{Repeat("[/b]", depth)}", limits).Parse())).IsTrue();

    /// <summary>Reads content of growing depth on a thread with a small stack, with every limit lifted.</summary>
    /// <param name="read">Reads content of a depth.</param>
    /// <returns>A task that finishes with true when every depth was read or refused.</returns>
    private static Task<bool> ReadDeeperAndDeeperAsync(Action<int, ControlResourceLimits> read)
    {
        var done = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(
            () =>
            {
                try
                {
                    var limits = new ControlResourceLimits
                    {
                        MaximumXmlNestingDepth = int.MaxValue,
                        MaximumInlineNestingDepth = int.MaxValue,
                        MaximumStyleChainLength = int.MaxValue,
                        MaximumHtmlNestingDepth = int.MaxValue,
                        MaximumRtfNestingDepth = int.MaxValue,
                        MaximumNestingDepth = int.MaxValue,
                    };
                    for (var depth = 32; depth <= DeepestTried; depth += depth / GrowthDivisor)
                    {
                        try
                        {
                            read(depth, limits);
                        }
                        catch (Exception exception) when (exception is InvalidDataException or FormatException)
                        {
                            // Content that the thread cannot walk is refused.
                        }
                    }

                    done.SetResult(true);
                }
                catch (Exception exception)
                {
                    done.SetException(exception);
                }
            },
            SmallStack);
        thread.Start();
        return done.Task;
    }

    /// <summary>Repeats text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="count">The number of times.</param>
    /// <returns>The repeated text.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static string Repeat(string text, int count) => new StringBuilder(text.Length * count).Insert(0, text, count).ToString();

    /// <summary>Makes a minimal DOCX package.</summary>
    /// <param name="body">The content of the body.</param>
    /// <param name="styles">The style definitions.</param>
    /// <returns>The package.</returns>
    private static byte[] Package(string body, string styles = "")
    {
        const string Relationships = "http://schemas.openxmlformats.org/package/2006/relationships";
        const string Office = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        using var output = new MemoryStream();
        using (var zip = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true))
        {
            Write(zip, "[Content_Types].xml", "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"/>");
            Write(zip, "_rels/.rels", $"<Relationships xmlns=\"{Relationships}\"><Relationship Id=\"r1\" Type=\"{Office}/officeDocument\" Target=\"word/document.xml\"/></Relationships>");
            Write(zip, "word/_rels/document.xml.rels", $"<Relationships xmlns=\"{Relationships}\"><Relationship Id=\"r1\" Type=\"{Office}/styles\" Target=\"styles.xml\"/></Relationships>");
            Write(zip, "word/styles.xml", $"<w:styles xmlns:w=\"{Word}\">{styles}</w:styles>");
            Write(zip, "word/document.xml", $"<w:document xmlns:w=\"{Word}\"><w:body>{body}</w:body></w:document>");
        }

        return output.ToArray();
    }

    /// <summary>Writes a part.</summary>
    /// <param name="zip">The package.</param>
    /// <param name="name">The part name.</param>
    /// <param name="content">The content.</param>
    private static void Write(ZipArchive zip, string name, string content)
    {
        using var stream = zip.CreateEntry(name).Open();
        stream.Write(Encoding.UTF8.GetBytes(content));
    }
}
