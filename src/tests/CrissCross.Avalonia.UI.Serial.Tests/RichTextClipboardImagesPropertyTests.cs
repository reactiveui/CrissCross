// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.HtmlRtfEdgePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextClipboardImages</c>.</summary>
public sealed class RichTextClipboardImagesPropertyTests
{
    /// <summary>The text that marks a picture held in the HTML itself.</summary>
    private const string Embedded = "base64";

    /// <summary>Checks a local image which cannot be opened is left as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task UnreadableLocalImage_IsNotEmbedded()
    {
        if (OperatingSystem.IsWindows())
        {
            return;
        }

        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.png");
        await File.WriteAllBytesAsync(path, new byte[SmallImage]);
        File.SetUnixFileMode(path, UnixFileMode.None);
        try
        {
            var html = $"<img src=\"{new Uri(path).AbsoluteUri}\">";
            var embedded = await RichTextClipboardImages.EmbedLocalImagesAsync(html, ControlResourceLimits.Default, CancellationToken.None);
            await Assert.That(embedded).DoesNotContain(Embedded);
        }
        finally
        {
            File.Delete(path);
        }
    }

    /// <summary>Checks a local image that another program holds for itself is left as it was, on every system.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task LocalImageHeldByAnotherReader_IsNotEmbedded()
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.png");
        await File.WriteAllBytesAsync(path, new byte[SmallImage]);
        try
        {
            var html = $"<img src=\"{new Uri(path).AbsoluteUri}\">";
            string whileHeld;
            await using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                whileHeld = await RichTextClipboardImages.EmbedLocalImagesAsync(html, ControlResourceLimits.Default, CancellationToken.None);
            }

            var afterwards = await RichTextClipboardImages.EmbedLocalImagesAsync(html, ControlResourceLimits.Default, CancellationToken.None);

            await Assert.That(whileHeld).DoesNotContain(Embedded);
            await Assert.That(afterwards).Contains(Embedded);
        }
        finally
        {
            File.Delete(path);
        }
    }

    /// <summary>Checks a local image over the limit is left as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OversizedLocalImage_IsNotEmbedded()
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.png");
        await File.WriteAllBytesAsync(path, new byte[SmallImage + 1]);
        try
        {
            var html = $"<img src=\"{new Uri(path).AbsoluteUri}\">";
            var embedded = await RichTextClipboardImages.EmbedLocalImagesAsync(html, new ControlResourceLimits { MaximumImageBytes = SmallImage }, CancellationToken.None);
            await Assert.That(embedded).DoesNotContain(Embedded);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
