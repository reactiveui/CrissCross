// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxFeatureFixtures;
using AvaloniaContextMenu = Avalonia.Controls.ContextMenu;
using AvaloniaMenuItem = Avalonia.Controls.MenuItem;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FormattedTextPresenter</c>.</summary>
public sealed partial class FormattedTextPresenterTests
{
    /// <summary>Inline images preserve the preceding run and participate in measured document positions.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FormattedTextPresenter_ImageInline_KeepsPreviousTextRunSplitSafe()
    {
        var document = new FlowDocument();
        const string imageSource =
            "data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAIAAAACCAYAAABytg0kAAAAAXNSR0IArs4c6QAAA"
            + "ARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAAQSURBVBhXY/jPwPCfARkAAB7zAf+x9MCaAAAAAElFTkSuQmCC";
        var presenter = new FormattedTextPresenter();

        document.SetText(
            $"{AlphabetText}<img src=\"{imageSource}\" "
                + $"width=\"{ExplicitImageWidth}\" height=\"{ExplicitImageWidth}\" />");
        presenter.Document = document;
        presenter.UpdateInlines();

        global::Avalonia.Controls.Documents.Run? firstRun = null;
        if (presenter.Inlines is not null)
        {
            foreach (var inline in presenter.Inlines)
            {
                if (inline is global::Avalonia.Controls.Documents.Run run)
                {
                    firstRun = run;
                }
            }
        }

        await Assert.That(firstRun?.Text).IsEqualTo(AlphabetText);
        await Assert.That(FindMeasuredInlineImageSource(presenter)).IsNotNull();
        var measured = presenter.MeasureDocument(ExplicitImageWidth * AlphabetText.Length);
        await Assert.That(measured.Height >= ExplicitImageWidth).IsTrue();
        await Assert.That(presenter.GetLayoutOffset(AlphabetText.Length)).IsEqualTo(AlphabetText.Length);
        await Assert.That(presenter.GetDocumentOffset(AlphabetText.Length + 1)).IsEqualTo(document.Length);
        await Assert.That(document.PlainText).IsEqualTo($"{AlphabetText}\uFFFC");
    }

    /// <summary>Verifies that remote images require an enabled loader and keep their requested size and alignment.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FormattedTextPresenter_RemoteImages_AreDisabledByDefaultAndUseOptInLoader()
    {
        var document = new FlowDocument();
        var remoteLoaderCalls = 0;
        var loadedImage = new TestImage(new global::Avalonia.Size(RemoteImageNaturalWidth, RemoteImageNaturalHeight));
        IImage? LoadRemoteImage(Uri _)
        {
            remoteLoaderCalls++;
            return loadedImage;
        }

        var presenter = new FormattedTextPresenter { RemoteImageLoader = LoadRemoteImage };

        document.SetText("<img src=\"https://example.invalid/photo.png\" align=\"Right\" />");
        TextSegment? imageSegment = null;
        foreach (var segment in document.Segments)
        {
            if (!segment.IsImage)
            {
                continue;
            }

            imageSegment = segment;
            break;
        }

        ArgumentNullException.ThrowIfNull(imageSegment);

        presenter.Document = document;
        await Assert.That(ShownPictures.Draw(presenter)).IsNull();
        await Assert.That(remoteLoaderCalls).IsEqualTo(0);

        presenter.IsRemoteImageLoadingEnabled = true;
        var imageElement = ShownPictures.Draw(presenter);

        await Assert.That(remoteLoaderCalls).IsEqualTo(1);
        await Assert.That(imageElement).IsNotNull();
        await Assert.That(imageElement!.Source).IsSameReferenceAs(loadedImage);
        await Assert.That(imageElement.Width).IsEqualTo(RemoteImageRenderedWidth);
        await Assert.That(imageElement.Height).IsEqualTo(RemoteImageRenderedHeight);
        await Assert.That(imageElement.HorizontalAlignment).IsEqualTo(HorizontalAlignment.Right);

        imageSegment.ImageWidth = ExplicitImageWidth;
        imageSegment.ImageHeight = ExplicitImageHeight;
        var explicitlySizedImage = ShownPictures.Draw(presenter);
        await Assert.That(explicitlySizedImage!.Width).IsEqualTo(ExplicitImageWidth);
        await Assert.That(explicitlySizedImage.Height).IsEqualTo(ExplicitImageHeight);

        presenter.RemoteImageLoader = static _ => throw new InvalidOperationException("Loader failure");
        await Assert.That(ShownPictures.Draw(presenter)).IsNull();
    }
}
