// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Animations;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Reactive.Avalonia.UI.Converters;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="FormattedTextPresenter"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class FormattedTextPresenterPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>Checks a new width lays content out as a presenter first measured at that width does, keeping its tables.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Measure_AtANewWidthLaysOutAsAFreshPresenterDoes()
    {
        const string Pixel = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==";
        string[] blocks =
        [
            "<p>pump valve alarm pump valve alarm pump valve alarm pump valve alarm</p>",
            "<p style=\"text-align:right\">plant floor notes about the pumps</p>",
            "<table><tbody><tr><td style=\"width:300px\">pump valve alarm pump valve</td><td>floor</td></tr></tbody></table>",
            "<table style=\"width:120px\"><tbody><tr><td>cell</td></tr></tbody></table>",
            $"<p><img src=\"data:image/png;base64,{Pixel}\" width=\"500\" height=\"20\"></p>",
        ];
        var block = Gen.Int[0, blocks.Length - 1].Select(index => blocks[index]);
        Gen.Select(block.Array[1, 6], Gen.Int[60, 700], Gen.Int[60, 700], Drawn.Of).Sample(
            static (chosen, first, second) =>
            {
                var document = new FlowDocument();
                document.SetText(string.Concat(chosen));
                var resized = new FormattedTextPresenter { Document = document, TextWrapping = global::Avalonia.Media.TextWrapping.Wrap };
                _ = resized.MeasureDocument(first);
                var grids = GetGrids(resized);
                var size = resized.MeasureDocument(second);
                var fresh = new FormattedTextPresenter { Document = document, TextWrapping = global::Avalonia.Media.TextWrapping.Wrap };
                var expected = fresh.MeasureDocument(second);
                resized.Arrange(new(size));
                fresh.Arrange(new(expected));

                var placed = true;
                for (var offset = 0; offset <= document.Length; offset++)
                {
                    placed &= resized.GetDocumentCaretRect(offset) == fresh.GetDocumentCaretRect(offset);
                }

                return size == expected && placed && grids.AsSpan().SequenceEqual(GetGrids(resized));
            },
            iter: Samples,
            threads: 1);

        await Assert.That(static () => new FormattedTextPresenter().MeasureDocument(1)).ThrowsNothing();
    }

    /// <summary>Checks a document loaded again without a notification is shown at the next new width.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Measure_AtANewWidthShowsADocumentLoadedAgain()
    {
        Gen.Select(Gen.Int[1, Samples], Gen.Int[1, Samples], Gen.Int[100, Largest], Drawn.Of).Sample(
            static (before, after, width) =>
            {
                var document = new FlowDocument();
                var loaded = new string('b', after);
                document.SetText($"<p>{new string('a', before)}</p>");
                var presenter = new FormattedTextPresenter { Document = document };
                _ = presenter.MeasureDocument(Largest + 1);
                document.SetText($"<p>{loaded}</p>");
                _ = presenter.MeasureDocument(width);
                return presenter.Inlines![0] is global::Avalonia.Controls.Documents.Run { Text: { } shown } && shown == loaded;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(static () => new FlowDocument()).ThrowsNothing();
    }

    /// <summary>Checks <c>IsRemoteImageLoadingEnabled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsRemoteImageLoadingEnabled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new FormattedTextPresenter()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsRemoteImageLoadingEnabled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsRemoteImageLoadingEnabled,
                    value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(nameof(FormattedTextPresenter.IsRemoteImageLoadingEnabled)).IsNotEmpty();
    }

    /// <summary>Checks <c>Document</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Document_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new FormattedTextPresenter()),
            Gen.Const(static () => new FlowDocument()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Document = value;
                return EqualityComparer<FlowDocument?>.Default.Equals(
                    target.Document,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(FormattedTextPresenter.DocumentProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(FormattedTextPresenter.DocumentProperty.Name).IsEqualTo(nameof(FormattedTextPresenter.Document));
    }

    /// <summary>Checks <c>DefaultForeground</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultForeground_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new FormattedTextPresenter()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.DefaultForeground = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.DefaultForeground,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(FormattedTextPresenter.DefaultForegroundProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(FormattedTextPresenter.DefaultForegroundProperty.Name).IsEqualTo(nameof(FormattedTextPresenter.DefaultForeground));
    }

    /// <summary>Checks <c>DefaultFontSize</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultFontSize_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new FormattedTextPresenter()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.DefaultFontSize = value;
                return EqualityComparer<double>.Default.Equals(
                    target.DefaultFontSize,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(FormattedTextPresenter.DefaultFontSizeProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(FormattedTextPresenter.DefaultFontSizeProperty.Name).IsEqualTo(nameof(FormattedTextPresenter.DefaultFontSize));
    }

    /// <summary>Gets the table grids a presenter shows.</summary>
    /// <param name="presenter">The presenter.</param>
    /// <returns>The grids.</returns>
    private static global::Avalonia.Controls.Grid[] GetGrids(FormattedTextPresenter presenter)
    {
        var grids = new List<global::Avalonia.Controls.Grid>();
        foreach (var inline in presenter.Inlines!)
        {
            if (inline is global::Avalonia.Controls.Documents.InlineUIContainer { Child: global::Avalonia.Controls.Grid grid })
            {
                grids.Add(grid);
            }
        }

        return [.. grids];
    }
}
