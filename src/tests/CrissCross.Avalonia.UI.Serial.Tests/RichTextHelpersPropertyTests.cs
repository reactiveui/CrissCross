// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of the editor's helper rules for files, images, text and formatting.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class RichTextHelpersPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 100;

    /// <summary>The most bytes a generated file holds.</summary>
    private const int MostBytes = 40;

    /// <summary>A PNG file name.</summary>
    private const string PngFile = "a.png";

    /// <summary>The PNG media type.</summary>
    private const string PngType = "image/png";

    /// <summary>The PNG file signature.</summary>
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    /// <summary>Checks an extension in any case decides the kind of a path.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Paths_AreSortedByTheirExtension()
    {
        string[] images = [".png", ".jpg", ".jpeg", ".gif", ".bmp", ".webp"];
        string[] texts = [".txt", ".md", ".markdown", ".csv", ".log", ".json", ".xml", ".html", ".htm", ".rtf"];
        string[] others = [".exe", ".svg", ".docx", string.Empty, ".pngx"];
        string[] all = [.. images, .. texts, .. others];

        Gen.Select(Gen.Int[0, all.Length - 1], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            (index, upper, address) =>
            {
                var extension = upper ? all[index].ToUpperInvariant() : all[index];
                var path = $"{(address ? "https://example.com/some/file" : "file")}{extension}";
                var isImage = images.Contains(all[index]);
                return Every.One(
                    RichTextBox.RichTextHelpers.IsSupportedImagePath($"file{extension}") == isImage,
                    RichTextBox.RichTextHelpers.IsSupportedImageSource($"  {path} ") == isImage,
                    RichTextBox.RichTextHelpers.IsSupportedTextFilePath($"file{extension}") == texts.Contains(all[index]));
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.RichTextHelpers.IsSupportedImagePath(null)).IsFalse();
        await Assert.That(RichTextBox.RichTextHelpers.IsSupportedImageSource(" ")).IsFalse();
        await Assert.That(RichTextBox.RichTextHelpers.IsSupportedTextFilePath(null)).IsFalse();
        await Assert.That(RichTextBox.RichTextHelpers.IsSupportedImageSource("data:image/png;base64,AA==")).IsTrue();
        await Assert.That(RichTextBox.RichTextHelpers.IsSupportedImageSource("data:image/svg+xml,x")).IsTrue();
        await Assert.That(RichTextBox.RichTextHelpers.IsSupportedImageSource("data:image/png")).IsFalse();
        await Assert.That(RichTextBox.RichTextHelpers.IsSupportedImageSource(TestAddresses.ForFile("a.gif"))).IsTrue();
    }

    /// <summary>Checks the media type and markup written for an image source.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Images_AreWrittenWithTheirTypeAndQuotedSource()
    {
        Drawn<string, string>[] kinds =
        [
            new("a.jpg", "image/jpeg"), new("a.JPEG", "image/jpeg"), new("a.gif", "image/gif"), new("a.bmp", "image/bmp"), new("a.webp", "image/webp"), new(PngFile, PngType), new("a", PngType),
        ];

        Gen.Select(Gen.Int[0, kinds.Length - 1], Gen.String[Gen.OneOf(Gen.Char['a', 'z'], Gen.Const('"'))], Drawn.Of).Sample(
            (index, name) => RichTextBox.RichTextHelpers.GetImageMimeType(kinds[index].First) == kinds[index].Second
                && RichTextBox.RichTextHelpers.CreateImageHtml(name) == $"<img src=\"{name.Replace("\"", "%22", StringComparison.Ordinal)}\" />",
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.RichTextHelpers.GetImageMimeType(null)).IsEqualTo(PngType);
    }

    /// <summary>Checks each of the editor's formatting entries, and only those, is recognised.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FormattingMenuHeaders_AreRecognised()
    {
        string?[] formatting = ["Bold", "Italic", "Underline", "Strikethrough", "Font", "Font Size", "Foreground", "Highlight"];
        string?[] others = [null, string.Empty, "Copy", "bold", "Font size"];

        Gen.Select(Gen.Int[0, formatting.Length - 1], Gen.Int[0, others.Length - 1], Drawn.Of).Sample(
            (held, other) => RichTextBox.RichTextHelpers.IsFormattingMenuHeader(formatting[held]) && !RichTextBox.RichTextHelpers.IsFormattingMenuHeader(others[other]),
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.RichTextHelpers.IsFormattingMenuHeader(null)).IsFalse();
    }

    /// <summary>Checks a segment has formatting exactly when its markup asks for some.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Formatting_IsFoundWhereMarkupAsksForIt()
    {
        string[] formatted =
        [
            "<b>x</b>", "<i>x</i>", "<u>x</u>", "<s>x</s>", "<span style=\"color:red\">x</span>", "<span style=\"background-color:red\">x</span>",
            "<span style=\"font-size:30px\">x</span>", "<span style=\"font-family:Courier\">x</span>", "<img src=\"a.png\">", "<p style=\"text-align:right\">x</p>",
        ];
        string[] plain = ["x", "<span>x</span>", "<div>x</div>"];

        Gen.Select(Gen.Int[0, formatted.Length - 1], Gen.Int[0, plain.Length - 1], Drawn.Of).Sample(
            (held, other) => HasFormatting(formatted[held]) && !HasFormatting(plain[other]),
            iter: Samples,
            threads: 1);

        await Assert.That(HasFormatting("x")).IsFalse();
    }

    /// <summary>Checks only text holding both angle brackets looks like markup, and blank clipboard text is empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClipboardText_IsSortedAndNormalised()
    {
        var limits = ControlResourceLimits.Default;

        Gen.String[Gen.OneOf(Gen.Char['a', 'z'], Gen.Const('<'), Gen.Const('>'), Gen.Const(' '))].Sample(
            text => RichTextBox.RichTextHelpers.LooksLikeHtml(text) == (text.Contains('<') && text.Contains('>'))
                && (RichTextBox.RichTextHelpers.NormalizeClipboardText(text, limits).Length == 0) == string.IsNullOrWhiteSpace(text),
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.RichTextHelpers.NormalizeClipboardText(null, limits)).IsEmpty();
        await Assert.That(RichTextBox.RichTextHelpers.NormalizeClipboardText("<html><body><!--StartFragment--><!--EndFragment--></body></html>", limits)).IsNotEmpty();
    }

    /// <summary>Checks a text file is read only within its limit, however its size is reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Text_IsReadOnlyWithinTheLimit()
    {
        await Gen.Select(Gen.Int[0, MostBytes], Gen.Int[0, MostBytes], Gen.Bool, Drawn.Of).SampleAsync(
            static async (length, limit, understated) =>
            {
                var content = Encoding.UTF8.GetBytes(new string('a', length));
                var read = await RichTextBox.RichTextHelpers.TryReadTextAsync(
                    () => Task.FromResult<ulong?>(understated ? 0UL : (ulong)length),
                    () => Task.FromResult<Stream>(new MemoryStream(content, false)),
                    limit);
                return length > limit ? read is null : read?.Length == length;
            },
            iter: Samples,
            threads: 1);

        var missing = await RichTextBox.RichTextHelpers.TryReadTextAsync(
            static () => Task.FromResult<ulong?>(null),
            static () => Task.FromException<Stream>(new FileNotFoundException()),
            MostBytes);
        await Assert.That(missing).IsNull();
    }

    /// <summary>Checks an image is embedded only when its bytes match its extension, and a file that cannot open gives nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImageData_IsEmbeddedWhenTheBytesMatchTheExtension()
    {
        await Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).SampleAsync(
            static async (signed, asPng) =>
            {
                var content = signed ? Png : [1, 1, 1];
                var uri = await RichTextBox.RichTextHelpers.TryCreateImageDataUriAsync(
                    () => Task.FromResult<Stream>(new MemoryStream(content, false)),
                    asPng ? PngFile : "a.jpg",
                    MostBytes);
                return (uri == $"data:image/png;base64,{Convert.ToBase64String(content)}") == (signed && asPng) && (uri is null) == !(signed && asPng);
            },
            iter: Samples,
            threads: 1);

        var refused = await RichTextBox.RichTextHelpers.TryCreateImageDataUriAsync(static () => Task.FromException<Stream>(new UnauthorizedAccessException()), PngFile, MostBytes);
        await Assert.That(refused).IsNull();
    }

    /// <summary>Checks a file held elsewhere is named by its address, and embedded or linked by what it holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoteFiles_AreNamedByTheirAddress()
    {
        Drawn<string, bool, string?>[] cases =
        [
            new("https://example.com/a.png", false, "https://example.com/a.png"),
            new("http://example.com/a.png", false, "http://example.com/a.png"),
            new("content://store/a.png", false, null),
            new("content://store/a.png", true, $"data:image/png;base64,{Convert.ToBase64String(Png)}"),
            new("content://store/a.txt", true, null),
        ];

        foreach (var (address, signed, source) in cases)
        {
            Uri location = new(address);
            var content = signed ? Png : new byte[] { 1 };
            Task<Stream> Open() => Task.FromResult<Stream>(new MemoryStream(content, false));

            await Assert.That(RichTextBox.RichTextHelpers.StorageItemPath(null, location)).IsEqualTo(location.AbsolutePath);
            await Assert.That(await RichTextBox.RichTextHelpers.TryCreateImageSourceAsync(Open, location, null, MostBytes)).IsEqualTo(source);
        }

        Gen.Int[0, MostBytes].Sample(
            static number => RichTextBox.RichTextHelpers.StorageItemPath(null, new($"folder/{number}.png", UriKind.Relative)) == $"folder/{number}.png",
            iter: Samples,
            threads: 1);
    }

    /// <summary>Checks dropping can be allowed on a control and ignores none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Drop_IsAllowedOnAControl()
    {
        var control = new global::Avalonia.Controls.Border();

        Gen.Bool.Sample(
            allow =>
            {
                RichTextBox.RichTextHelpers.SetAllowDrop(control, allow);
                RichTextBox.RichTextHelpers.SetAllowDrop(null, allow);
                return global::Avalonia.Input.DragDrop.GetAllowDrop(control) == allow;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(control.IsInitialized).IsFalse();
    }

    /// <summary>Determines whether any segment of some markup has formatting.</summary>
    /// <param name="html">The markup.</param>
    /// <returns><see langword="true"/> when one does.</returns>
    private static bool HasFormatting(string html)
    {
        var document = new FlowDocument();
        document.SetText(html);
        foreach (var segment in document.Segments)
        {
            if (RichTextBox.RichTextHelpers.HasFormatting(segment))
            {
                return true;
            }
        }

        return false;
    }
}
