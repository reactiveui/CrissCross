// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.PresenterEdgePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FormattedTextPresenter</c>.</summary>
public sealed partial class FormattedTextPresenterPropertyTests
{
    /// <summary>Checks sources that hold no usable image give nothing back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Image_IsNotLoadedFromAnUnusableSource()
    {
        string[] sources =
        [
            "avares://CrissCross.Avalonia.UI/Assets/missing.png",
            "avares://No.Such.Assembly/missing.png",
            "resm:Missing.Name",
            "resm:Missing.Name?assembly=No.Such.Assembly",
            "ftp://example.com/picture.png",
            "mailto:someone@example.com",
            "avares://",
            "http://[",
            "https://example.com/picture.png",
            "data:image/png;base64,!!!!",
        ];
        var presenter = new FormattedTextPresenter();

        Gen.Int[0, sources.Length - 1].Sample(index => presenter.LoadUncachedImage(sources[index]) is null, iter: PresenterEdgePropertyFixtures.Samples, threads: 1);

        foreach (var source in sources)
        {
            await Assert.That(presenter.LoadUncachedImage(source)).IsNull();
        }
    }

    /// <summary>Checks an image the application holds as an asset loads at its size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Image_IsLoadedFromAnApplicationAsset()
    {
        var address = $"avares://{typeof(PresenterEdgePropertyFixtures).Assembly.GetName().Name}/Assets/pixel.png";

        var image = new FormattedTextPresenter().LoadUncachedImage(address);

        await Assert.That(image!.Size).IsEqualTo(new(AssetWidth, AssetHeight));
    }

    /// <summary>Checks a file the user may not read gives no image.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Image_IsNotLoadedFromAFileThatMayNotBeRead()
    {
        if (OperatingSystem.IsWindows())
        {
            return;
        }

        var folder = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(folder.FullName, "picture.png");
            await File.WriteAllTextAsync(path, "x");
            File.SetUnixFileMode(path, UnixFileMode.None);

            await Assert.That(new FormattedTextPresenter().LoadUncachedImage(path)).IsNull();
        }
        finally
        {
            folder.Delete(true);
        }
    }

    /// <summary>Checks only file, address and format errors count as an image that cannot be loaded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task IsLoadFailure_CoversFileAndFormatErrorsOnly()
    {
        Exception[] loading = [new IOException(), new UnauthorizedAccessException(), new InvalidOperationException(), new NotSupportedException(), new ArgumentException("x")];
        Exception[] faults = [new TimeoutException(), new OperationCanceledException(), new FormatException()];

        Gen.Select(Gen.Int[0, loading.Length - 1], Gen.Int[0, faults.Length - 1], Drawn.Of).Sample(
            (held, fault) => FormattedTextPresenter.IsLoadFailure(loading[held]) && !FormattedTextPresenter.IsLoadFailure(faults[fault]),
            iter: PresenterEdgePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(FormattedTextPresenter.IsLoadFailure(new FileNotFoundException())).IsTrue();
    }

    /// <summary>Checks measured line ranges run through the whole document in order, for any mix of blocks.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task LineRanges_RunThroughTheDocumentInOrder()
    {
        Gen.Int[0, Kinds - 1].Array[1, Blocks].Sample(RangesAreOrdered, iter: PresenterEdgePropertyFixtures.Samples, threads: 1);

        await Assert.That(new FormattedTextPresenter().GetDocumentOffset(0)).IsEqualTo(0);
    }

    /// <summary>Checks a run has the formatting of its text and the defaults, whatever the presenter has and is later given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Runs_HaveTheFormattingOfTheirText()
    {
        const double defaultSize = 14;
        const double ownSize = 20;
        var weights = Gen.OneOf(FontWeight.Normal, FontWeight.Bold);
        var styles = Gen.OneOf(FontStyle.Normal, FontStyle.Italic);
        Gen.Select(weights, styles, Gen.OneOf(defaultSize, ownSize), Gen.Bool, weights, styles, Drawn.Of).Sample(
            static (weight, style, size, hasDefault, laterWeight, laterStyle) =>
            {
                var document = new FlowDocument();
                document.SetText("<p>a<b>b</b><i>c</i><span style='font-size:20px;color:red'>d</span></p>");
                var fallback = hasDefault ? Brushes.Blue : null;
                var presenter = new FormattedTextPresenter { FontWeight = weight, FontStyle = style, FontSize = size, DefaultForeground = fallback, Foreground = Brushes.Green, Document = document };
                var isBuilt = HasFormatting(presenter);
                presenter.FontWeight = laterWeight;
                presenter.FontStyle = laterStyle;
                return isBuilt && HasFormatting(presenter);
            },
            iter: PresenterEdgePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new FormattedTextPresenter().DefaultFontSize).IsEqualTo(defaultSize);
    }

    /// <summary>Checks a presenter whose inline list was taken away builds its text again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task UpdateInlines_RebuildsAListThatWasTakenAway()
    {
        Gen.Int[0, Kinds - 1].Array[1, Blocks].Sample(
            static blocks =>
            {
                var presenter = Create(blocks);
                var held = presenter.Inlines!.Count;
                presenter.Inlines = null;
                presenter.UpdateInlines();
                return presenter.Inlines!.Count == held;
            },
            iter: PresenterEdgePropertyFixtures.Samples,
            threads: 1);

        var empty = new FormattedTextPresenter { Inlines = null };
        empty.UpdateInlines();
        await Assert.That(empty.Inlines!.Count).IsEqualTo(0);
    }
}
