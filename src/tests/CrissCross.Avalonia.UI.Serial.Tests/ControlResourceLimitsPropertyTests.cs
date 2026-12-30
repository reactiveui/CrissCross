// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO.Compression;
using System.Text;
using System.Xml.Linq;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.BBCode;
#endif
using Avalonia.Controls.Documents;
using CsCheck;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>
/// Checks that every limit is honoured at any chosen value: what measures the limit is accepted and what measures one more is
/// refused, through <see cref="ControlResourceLimits.Default"/> and on one control.
/// </summary>
/// <remarks>These tests replace the default limits, so nothing runs beside them.</remarks>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class ControlResourceLimitsPropertyTests
{
    /// <summary>The number of values tried for each limit.</summary>
    private const int Iterations = 12;

    /// <summary>The start of an embedded image.</summary>
    private const string EmbeddedImage = "data:image/png";

    /// <summary>A stylesheet rule.</summary>
    private const string Rule = "p{color:red}";

    /// <summary>Where the width of a PNG image is written.</summary>
    private const int PngWidthOffset = 16;

    /// <summary>Where the height of a PNG image is written.</summary>
    private const int PngHeightOffset = 20;

    /// <summary>The characters of a bold tag besides its padding.</summary>
    private const int BoldTagLength = 3;

    /// <summary>The depth of the first table that is inside another.</summary>
    private const int NestedTable = 2;

    /// <summary>A PNG image that can be decoded.</summary>
    private const string PictureBase64 =
        "iVBORw0KGgoAAAANSUhEUgAAAAIAAAACCAYAAABytg0kAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAAQSURBVBhXY/jPwPCfARkAAB7zAf+x9MCaAAAAAElFTkSuQmCC";

    /// <summary>A PNG image of one pixel.</summary>
    private const string TinyPngBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+j5XcAAAAASUVORK5CYII=";

    /// <summary>The namespace of a Word document.</summary>
    private const string Word = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";

    /// <summary>The namespace of package relationships.</summary>
    private const string Relationships = "http://schemas.openxmlformats.org/package/2006/relationships";

    /// <summary>The namespace of office relationships.</summary>
    private const string Office = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

    /// <summary>Verifies the size of a DOCX package is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PackageBytes_AreHonoured()
    {
        Honours(
            Gen.Int[1, 3000],
            static (limits, value) => limits with { MaximumPackageBytes = value },
            static n =>
            {
                var data = Package($"<w:p><w:r><w:t>{new string('a', n)}</w:t></w:r></w:p>");
                var expanded = 0L;
                foreach (var part in ReadParts(data))
                {
                    expanded += part.LongLength;
                }

                return new(Math.Max(data.LongLength, expanded), own => Loads(data, own));
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the size of one XML part is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task XmlPartBytes_AreHonoured()
    {
        Honours(
            Gen.Int[1, 3000],
            static (limits, value) => limits with { MaximumXmlPartBytes = value },
            static n =>
            {
                var data = Package($"<w:p><w:r><w:t>{new string('a', n)}</w:t></w:r></w:p>");
                return new(Largest(data, static p => p.LongLength), own => Loads(data, own));
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the number of elements of an XML part is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task XmlElements_AreHonoured()
    {
        Honours(
            Gen.Int[1, 200],
            static (limits, value) => limits with { MaximumXmlElements = (int)value },
            static n =>
            {
                var data = Package(Repeat("<w:p><w:r><w:t>a</w:t></w:r></w:p>", n));
                return new(Largest(data, CountElements), own => Loads(data, own));
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the nesting of an XML part is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task XmlNestingDepth_IsHonoured()
    {
        Honours(
            Gen.Int[1, 100],
            static (limits, value) => limits with { MaximumXmlNestingDepth = (int)value },
            static n =>
            {
                var data = Package($"{Repeat("<w:ins>", n)}{Repeat("</w:ins>", n)}<w:p/>");
                return new(Largest(data, CountLevels), own => Loads(data, own));
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the nesting of hyperlinks and tracked changes in a paragraph is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InlineNestingDepth_IsHonoured()
    {
        Honours(
            Gen.Int[2, 100],
            static (limits, value) => limits with { MaximumInlineNestingDepth = (int)value },
            static n =>
            {
                var data = Package($"<w:p>{Repeat("<w:ins w:id=\"1\">", n)}<w:r><w:t>a</w:t></w:r>{Repeat("</w:ins>", n)}</w:p>");
                return new(n, own => Loads(data, own));
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the length of a chain of styles is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StyleChainLength_IsHonoured()
    {
        Honours(
            Gen.Int[2, 100],
            static (limits, value) => limits with { MaximumStyleChainLength = (int)value },
            static n =>
            {
                var styles = new StringBuilder();
                for (var i = 0; i < n; i++)
                {
                    _ = styles.Append("<w:style w:type=\"paragraph\" w:styleId=\"s").Append(i).Append("\">");
                    _ = styles.Append(i + 1 < n ? $"<w:basedOn w:val=\"s{i + 1}\"/>" : string.Empty).Append("</w:style>");
                }

                var data = Package("<w:p><w:pPr><w:pStyle w:val=\"s0\"/></w:pPr><w:r><w:t>a</w:t></w:r></w:p>", styles.ToString());
                return new(n, own => Loads(data, own));
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the number of drawings is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Drawings_AreHonoured()
    {
        Honours(
            Gen.Int[2, 12],
            static (limits, value) => limits with { MaximumDrawings = (int)value },
            static n =>
            {
                var data = DocxDocumentConverter.ToDocx($"<p>{Repeat($"<img src=\"data:image/png;base64,{TinyPngBase64}\">", n)}</p>");
                return new(n, own => Loads(data, own));
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the characters that a DOCX document is read as are bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DocumentCharacters_AreHonoured()
    {
        Honours(
            Gen.Int[1, 2000],
            static (limits, value) => limits with { MaximumDocumentCharacters = (int)value },
            static n =>
            {
                var data = Package($"<w:p><w:r><w:t>{new string('a', n)}</w:t></w:r></w:p>");
                var written = DocxDocumentConverter.ToHtml(data).IndexOf("<template data-docx-package", StringComparison.Ordinal);
                return new(written, own => Loads(data, own));
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the cells of one table are bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TableCells_AreHonoured()
    {
        Honours(
            Gen.Select(Gen.Int[1, 12], Gen.Int[2, 12], Drawn.Of),
            static (limits, value) => limits with { MaximumTableCells = (int)value },
            static size =>
            {
                var (rows, columns) = size;
                var html = $"<table>{Repeat($"<tr>{Repeat("<td>a</td>", columns)}</tr>", rows)}</table>";
                return new(rows * columns, own => Loads(html, RichTextDataFormat.Html, own));
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the columns of a table are bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TableColumns_AreHonoured()
    {
        Honours(
            Gen.Int[2, 200],
            static (limits, value) => limits with { MaximumTableColumns = (int)value },
            static n => new(n, own => Loads($"<table><tr><td colspan=\"{n}\">a</td></tr></table>", RichTextDataFormat.Html, own)));
        await Task.CompletedTask;
    }

    /// <summary>Verifies the cells of all the tables of a document are bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DocumentTableCells_AreHonoured()
    {
        Honours(
            Gen.Int[2, 30],
            static (limits, value) => limits with { MaximumDocumentTableCells = value },
            static n => new(n, own => Loads(Repeat("<table><tr><td>a</td></tr></table>", n), RichTextDataFormat.Html, own)));
        await Task.CompletedTask;
    }

    /// <summary>Verifies the nesting of HTML is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HtmlNestingDepth_IsHonoured()
    {
        Honours(
            Gen.Int[2, 150],
            static (limits, value) => limits with { MaximumHtmlNestingDepth = (int)value },
            static n => new(n, own => Loads($"{Repeat("<div>", n)}a{Repeat("</div>", n)}", RichTextDataFormat.Html, own)));
        await Task.CompletedTask;
    }

    /// <summary>Verifies the characters of the stylesheets are bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StylesheetCharacters_AreHonoured()
    {
        Honours(
            Gen.Int[20, 2000],
            static (limits, value) => limits with { MaximumStylesheetCharacters = (int)value },
            static n => new(n, own => Loads($"<style>{Rule}{new string(' ', n - Rule.Length)}</style><p>a</p>", RichTextDataFormat.Html, own)));
        await Task.CompletedTask;
    }

    /// <summary>Verifies the number of stylesheet rules is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StylesheetRules_AreHonoured()
    {
        Honours(
            Gen.Int[2, 100],
            static (limits, value) => limits with { MaximumStylesheetRules = (int)value },
            static n => new(n, own => Loads($"<style>{Repeat("p{color:red}", n)}</style><p>a</p>", RichTextDataFormat.Html, own)));
        await Task.CompletedTask;
    }

    /// <summary>Verifies what stylesheets add to the elements is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InlinedStyleCharacters_AreHonoured()
    {
        Honours(
            Gen.Int[1, 40],
            static (limits, value) => limits with { MaximumInlinedStyleCharacters = (int)value },
            static n => new(n * "color:red;".Length, own => Loads($"<style>p{{color:red}}</style>{Repeat("<p>a</p>", n)}", RichTextDataFormat.Html, own)));
        await Task.CompletedTask;
    }

    /// <summary>Verifies the nesting of RTF groups is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RtfNestingDepth_IsHonoured()
    {
        Honours(
            Gen.Int[2, 100],
            static (limits, value) => limits with { MaximumRtfNestingDepth = (int)value },
            static n => new(n, own => Loads($"{{\\rtf1 {new string('{', n)}a{new string('}', n)}}}", RichTextDataFormat.Rtf, own)));
        await Task.CompletedTask;
    }

    /// <summary>Verifies the nesting of RTF tables is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RtfTableDepth_IsHonoured()
    {
        Honours(
            Gen.Int[2, 30],
            static (limits, value) => limits with { MaximumRtfTableDepth = (int)value },
            static n =>
            {
                var rtf = new StringBuilder("{\\rtf1\\trowd\\cellx1000\\intbl a");
                for (var depth = NestedTable; depth <= n; depth++)
                {
                    _ = rtf.Append("\\itap").Append(depth).Append(" a");
                }

                for (var depth = n; depth >= NestedTable; depth--)
                {
                    _ = rtf.Append("\\itap").Append(depth).Append("\\nestcell{\\*\\nesttableprops\\trowd\\cellx500\\nestrow}");
                }

                var source = rtf.Append("\\itap1\\cell\\row\\pard}").ToString();
                return new(n, own => Loads(source, RichTextDataFormat.Rtf, own));
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the length of an RTF font name is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontNameLength_IsHonoured()
    {
        Honours(
            Gen.Int[2, 600],
            static (limits, value) => limits with { MaximumFontNameLength = (int)value },
            static n => new(n, own => Loads($"{{\\rtf1{{\\fonttbl{{\\f0 {new string('a', n)};}}}}a}}", RichTextDataFormat.Rtf, own)));
        await Task.CompletedTask;
    }

    /// <summary>Verifies the number of RTF fonts is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Fonts_AreHonoured()
    {
        Honours(
            Gen.Int[2, 100],
            static (limits, value) => limits with { MaximumFonts = (int)value },
            static n =>
            {
                var fonts = new StringBuilder("{\\rtf1{\\fonttbl");
                for (var i = 0; i < n; i++)
                {
                    _ = fonts.Append("{\\f").Append(i).Append(" Arial;}");
                }

                var source = fonts.Append("}a}").ToString();
                return new(n, own => Loads(source, RichTextDataFormat.Rtf, own));
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the number of undo steps is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UndoSteps_AreHonoured()
    {
        Honours(
            Gen.Int[2, 12],
            static (limits, value) => limits with { MaximumUndoSteps = (int)value },
            static n => new(n, own =>
            {
                var editor = Editor(own);
                for (var i = 0; i < n; i++)
                {
                    _ = editor.TryDropText("a");
                }

                var undone = 0;
                while (editor.CanUndo)
                {
                    editor.Undo();
                    undone++;
                }

                return undone == n;
            }));
        await Task.CompletedTask;
    }

    /// <summary>Verifies the memory of the undo steps is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UndoBytes_AreHonoured()
    {
        Honours(
            Gen.Int[1, 2000],
            static (limits, value) => limits with { MaximumUndoBytes = value },
            static n => new(n * sizeof(char), own =>
            {
                var editor = Editor(own);
                editor.Text = new('a', n);
                _ = editor.TryDropText("b");
                return editor.CanUndo;
            }));
        await Task.CompletedTask;
    }

    /// <summary>Verifies the size of an image file that is shown is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImageBytes_AreHonoured()
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.png");
        try
        {
            Honours(
                Gen.Int[0, 5000],
                static (limits, value) => limits with { MaximumImageBytes = value },
                n =>
                {
                    byte[] data = [.. Convert.FromBase64String(PictureBase64), .. new byte[n]];
                    return new(data.Length, own =>
                    {
                        File.WriteAllBytes(path, data);
                        return new FormattedTextPresenter { ResourceLimits = own }.LoadUncachedImage(path) is not null;
                    });
                });
        }
        finally
        {
            File.Delete(path);
        }

        await Task.CompletedTask;
    }

    /// <summary>Verifies the pixels of an image that is decoded are bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImagePixels_AreHonoured()
    {
        Honours(
            Gen.Select(Gen.Int[1, 300], Gen.Int[2, 300], Drawn.Of),
            static (limits, value) => limits with { MaximumImagePixels = value },
            static size =>
            {
                var (width, height) = size;
                var data = Convert.FromBase64String(TinyPngBase64);
                System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(data.AsSpan(PngWidthOffset), width);
                System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(data.AsSpan(PngHeightOffset), height);
                return new(width * height, _ => RichTextImageFiles.CanDecode(data, (_ ?? ControlResourceLimits.Default).MaximumImagePixels));
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the number of images that a paste embeds is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Task PastedImages_AreHonoured() =>
        HonoursPasteAsync(static (limits, value) => limits with { MaximumPastedImages = (int)value }, static (count, _) => count);

    /// <summary>Verifies the image bytes that a paste embeds are bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Task PastedImageBytes_AreHonoured() =>
        HonoursPasteAsync(static (limits, value) => limits with { MaximumPastedImageBytes = value }, static (count, length) => count * length);

    /// <summary>Verifies the nesting of BBCode tags is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NestingDepth_IsHonoured()
    {
        Honours(
            Gen.Int[2, 100],
            static (limits, value) => limits with { MaximumNestingDepth = (int)value },
            static n => new(n, own => !Rendered($"{Repeat("[b]", n)}a{Repeat("[/b]", n)}", own).Contains('[')));
        await Task.CompletedTask;
    }

    /// <summary>Verifies the length of a BBCode tag is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TagLength_IsHonoured()
    {
        Honours(
            Gen.Int[5, 500],
            static (limits, value) => limits with { MaximumTagLength = (int)value },
            static n => new(n, own => Rendered($"[b{new string(' ', n - BoldTagLength)}]x[/b]", own) == "x"));
        await Task.CompletedTask;
    }

    /// <summary>Verifies the number of waiting snackbars is bounded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task QueuedMessages_AreHonoured()
    {
        Honours(
            Gen.Int[2, 40],
            static (limits, value) => limits with { MaximumQueuedMessages = (int)value },
            static n => new(n, own =>
            {
                using var presenter = new CountingPresenter { ResourceLimits = own };

                // The first snackbar is shown at once, so it does not wait.
                for (var i = 0; i <= n; i++)
                {
                    presenter.AddToQueue(new Snackbar { Timeout = TimeSpan.FromHours(1) });
                }

                return presenter.Waiting == n;
            }));
        await Task.CompletedTask;
    }

    /// <summary>Checks a limit at what an input measures and one below, through the default limits and on one control.</summary>
    /// <typeparam name="T">The description of an input.</typeparam>
    /// <param name="sizes">The inputs.</param>
    /// <param name="with">Sets the limit.</param>
    /// <param name="probe">Makes the input.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void Honours<T>(Gen<T> sizes, Func<ControlResourceLimits, long, ControlResourceLimits> with, Func<T, Probe> probe) =>
        sizes.Sample(
            size =>
            {
                var original = ControlResourceLimits.Default;
                try
                {
                    var (quantity, accepts) = probe(size);
                    var enough = with(original, quantity);
                    var short_ = with(original, quantity - 1);

                    ControlResourceLimits.Default = enough;
                    var throughDefault = accepts(null);
                    var overriddenDown = accepts(short_);
                    ControlResourceLimits.Default = short_;
                    var refusedByDefault = accepts(null);
                    var overriddenUp = accepts(enough);

                    return throughDefault && !overriddenDown && !refusedByDefault && overriddenUp
                        ? true
                        : throw new InvalidOperationException(
                            $"quantity {quantity}: default {throughDefault}, control below {overriddenDown}, default below {refusedByDefault}, control {overriddenUp}");
                }
                finally
                {
                    ControlResourceLimits.Default = original;
                }
            },
            iter: Iterations,
            threads: 1);

    /// <summary>Checks a limit of the images that a paste embeds.</summary>
    /// <param name="with">Sets the limit.</param>
    /// <param name="measure">Gets the quantity for a number of images of a length.</param>
    /// <returns>A task representing the check.</returns>
    private static async Task HonoursPasteAsync(Func<ControlResourceLimits, long, ControlResourceLimits> with, Func<int, int, long> measure)
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.png");
        var image = Convert.FromBase64String(TinyPngBase64);
        await File.WriteAllBytesAsync(path, image);
        var original = ControlResourceLimits.Default;
        try
        {
            foreach (var count in Gen.Int[2, 30].Array[Iterations].Single())
            {
                var html = Repeat($"<img src=\"{path}\">", count);
                var enough = with(original, measure(count, image.Length));
                var short_ = with(original, measure(count, image.Length) - 1);

                var own = await RichTextClipboardImages.EmbedLocalImagesAsync(html, enough, CancellationToken.None);
                var ownShort = await RichTextClipboardImages.EmbedLocalImagesAsync(html, short_, CancellationToken.None);
                ControlResourceLimits.Default = short_;
                var byDefault = await RichTextClipboardImages.EmbedLocalImagesAsync(html, CancellationToken.None);
                ControlResourceLimits.Default = original;

                await Assert.That(Count(own, EmbeddedImage)).IsEqualTo(count);
                await Assert.That(Count(ownShort, EmbeddedImage)).IsEqualTo(count - 1);
                await Assert.That(Count(byDefault, EmbeddedImage)).IsEqualTo(count - 1);
            }
        }
        finally
        {
            ControlResourceLimits.Default = original;
            File.Delete(path);
        }
    }

    /// <summary>Counts the occurrences of a piece of text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="piece">The piece.</param>
    /// <returns>The count.</returns>
    private static int Count(string text, string piece) => text.Split(piece).Length - 1;

    /// <summary>Repeats text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="count">The number of times.</param>
    /// <returns>The repeated text.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static string Repeat(string text, int count) => new StringBuilder(text.Length * count).Insert(0, text, count).ToString();

    /// <summary>Creates an editor.</summary>
    /// <param name="limits">The limits of the editor.</param>
    /// <returns>The editor.</returns>
    private static RichTextBox Editor(ControlResourceLimits? limits) => new() { ResourceLimits = limits };

    /// <summary>Loads text into an editor.</summary>
    /// <param name="content">The content.</param>
    /// <param name="format">Its format.</param>
    /// <param name="limits">The limits of the editor.</param>
    /// <returns>Whether it was accepted.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool Loads(string content, RichTextDataFormat format, ControlResourceLimits? limits) =>
        Loads(Encoding.Latin1.GetBytes(content), format, limits);

    /// <summary>Loads a DOCX package into an editor.</summary>
    /// <param name="data">The package.</param>
    /// <param name="limits">The limits of the editor.</param>
    /// <returns>Whether it was accepted.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool Loads(byte[] data, ControlResourceLimits? limits) => Loads(data, RichTextDataFormat.Docx, limits);

    /// <summary>Loads content into an editor, which keeps its document when it refuses.</summary>
    /// <param name="data">The content.</param>
    /// <param name="format">Its format.</param>
    /// <param name="limits">The limits of the editor.</param>
    /// <returns>Whether it was accepted.</returns>
    /// <exception cref="InvalidOperationException">A refusal changed the document.</exception>
    private static bool Loads(byte[] data, RichTextDataFormat format, ControlResourceLimits? limits)
    {
        var editor = Editor(limits);
        editor.Text = "kept";
        try
        {
            using var stream = new MemoryStream(data);
            editor.Load(stream, format);
            return true;
        }
        catch (Exception exception) when (exception is InvalidDataException or FormatException)
        {
            return editor.Text == "kept" ? false : throw new InvalidOperationException("A refusal changed the document.", exception);
        }
    }

    /// <summary>Gets the text that a BBCode block shows.</summary>
    /// <param name="source">The BBCode.</param>
    /// <param name="limits">The limits of the block.</param>
    /// <returns>The text.</returns>
    private static string Rendered(string source, ControlResourceLimits? limits)
    {
        var block = new BBCodeBlock { ResourceLimits = limits, BBCode = source };
        var text = new StringBuilder();
        Append(text, block.Inlines!);
        return text.ToString();
    }

    /// <summary>Appends the text of inlines.</summary>
    /// <param name="text">The destination.</param>
    /// <param name="inlines">The inlines.</param>
    private static void Append(StringBuilder text, InlineCollection inlines)
    {
        foreach (var inline in inlines)
        {
            if (inline is Run run)
            {
                _ = text.Append(run.Text);
            }
            else if (inline is Span span)
            {
                Append(text, span.Inlines);
            }
        }
    }

    /// <summary>Makes a minimal DOCX package.</summary>
    /// <param name="body">The content of the body.</param>
    /// <param name="styles">The style definitions.</param>
    /// <returns>The package.</returns>
    private static byte[] Package(string body, string styles = "")
    {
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

    /// <summary>Reads the parts of a package.</summary>
    /// <param name="data">The package.</param>
    /// <returns>The content of each part.</returns>
    private static List<byte[]> ReadParts(byte[] data)
    {
        using var zip = new ZipArchive(new MemoryStream(data), ZipArchiveMode.Read);
        var parts = new List<byte[]>();
        foreach (var entry in zip.Entries)
        {
            using var stream = entry.Open();
            using var content = new MemoryStream();
            stream.CopyTo(content);
            parts.Add(content.ToArray());
        }

        return parts;
    }

    /// <summary>Gets the largest measure of the parts of a package.</summary>
    /// <param name="data">The package.</param>
    /// <param name="measure">Measures a part.</param>
    /// <returns>The largest measure.</returns>
    private static long Largest(byte[] data, Func<byte[], long> measure)
    {
        var largest = 0L;
        foreach (var part in ReadParts(data))
        {
            largest = Math.Max(largest, measure(part));
        }

        return largest;
    }

    /// <summary>Counts the elements of an XML part.</summary>
    /// <param name="data">The part.</param>
    /// <returns>The count.</returns>
    private static long CountElements(byte[] data)
    {
        var count = 0L;
        foreach (var unused in XDocument.Load(new MemoryStream(data)).Descendants())
        {
            count++;
        }

        return count;
    }

    /// <summary>Counts the levels of elements of an XML part.</summary>
    /// <param name="data">The part.</param>
    /// <returns>The deepest level.</returns>
    private static long CountLevels(byte[] data)
    {
        var deepest = 0L;
        foreach (var element in XDocument.Load(new MemoryStream(data)).Descendants())
        {
            var levels = 0L;
            for (var current = element; current is not null; current = current.Parent)
            {
                levels++;
            }

            deepest = Math.Max(deepest, levels);
        }

        return deepest;
    }

    /// <summary>A presenter that shows how many snackbars wait.</summary>
    private sealed class CountingPresenter : SnackbarPresenter
    {
        /// <summary>Gets the number of waiting snackbars.</summary>
        internal int Waiting => Queue.Count;
    }

    /// <summary>An input and what it measures.</summary>
    /// <param name="Quantity">What the input measures in the unit of the limit.</param>
    /// <param name="Accepts">Gives the input to a control with limits of its own, or none, and determines whether it was accepted.</param>
    private sealed record Probe(long Quantity, Func<ControlResourceLimits?, bool> Accepts);
}
