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

/// <summary>Properties of <see cref="RichTextBox"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class RichTextBoxPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>Checks only a page with a finite width and height above zero is taken.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PageSize_TakesOnlyPositiveSides()
    {
        var side = Gen.Int[-Largest, Largest].Select(static value => (double)value);
        Gen.Select(side, side, Drawn.Of).Sample(
            static (width, height) =>
            {
                var target = new RichTextBox();
                var size = new global::Avalonia.Size(width, height);
                var isValid = width > 0 && height > 0;
                try
                {
                    target.PageSize = size;
                }
                catch (ArgumentException)
                {
                    return !isValid;
                }

                return isValid && target.PageSize == size;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(static () => new RichTextBox { PageSize = default }).Throws<ArgumentException>();
    }

    /// <summary>Checks margins are taken only when every side is zero or more.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PagePadding_TakesOnlySidesOfZeroOrMore()
    {
        var side = Gen.Int[-Largest, Largest].Select(static value => (double)value);
        Gen.Select(side, side, side, side, Drawn.Of).Sample(
            static (left, top, right, bottom) =>
            {
                var target = new RichTextBox();
                var padding = new global::Avalonia.Thickness(left, top, right, bottom);
                var isValid = left >= 0 && top >= 0 && right >= 0 && bottom >= 0;
                try
                {
                    target.PagePadding = padding;
                }
                catch (ArgumentException)
                {
                    return !isValid;
                }

                return isValid && target.PagePadding == padding;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(static () => new RichTextBox { PagePadding = new(-1) }).Throws<ArgumentException>();
    }

    /// <summary>Checks only a finite spacing of zero or more is taken.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PageSpacing_TakesOnlyFiniteSpacingOfZeroOrMore()
    {
        Gen.OneOf(Gen.Double, Gen.Const(0D), Gen.Const(double.NaN), Gen.Const(double.PositiveInfinity)).Sample(
            static spacing =>
            {
                var target = new RichTextBox();
                var before = target.PageSpacing;
                var isValid = double.IsFinite(spacing) && spacing >= 0;
                try
                {
                    target.PageSpacing = spacing;
                }
                catch (ArgumentException)
                {
                    return !isValid && target.PageSpacing.CompareTo(before) == 0;
                }

                return isValid && target.PageSpacing.CompareTo(spacing) == 0;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(static () => new RichTextBox { PageSpacing = -1 }).Throws<ArgumentException>();
    }

    /// <summary>Checks <c>IsPageLayoutEnabled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsPageLayoutEnabled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsPageLayoutEnabled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsPageLayoutEnabled,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.IsPageLayoutEnabledProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.IsPageLayoutEnabledProperty.Name).IsEqualTo(nameof(RichTextBox.IsPageLayoutEnabled));
    }

    /// <summary>Checks <c>Text</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Text_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Text = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.Text,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.TextProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.TextProperty.Name).IsEqualTo(nameof(RichTextBox.Text));
    }

    /// <summary>Checks <c>AcceptsReturn</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AcceptsReturn_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.AcceptsReturn = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.AcceptsReturn,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.AcceptsReturnProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.AcceptsReturnProperty.Name).IsEqualTo(nameof(RichTextBox.AcceptsReturn));
    }

    /// <summary>Checks <c>AcceptsTab</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AcceptsTab_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.AcceptsTab = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.AcceptsTab,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.AcceptsTabProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.AcceptsTabProperty.Name).IsEqualTo(nameof(RichTextBox.AcceptsTab));
    }

    /// <summary>Checks <c>IsReadOnly</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsReadOnly_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsReadOnly = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsReadOnly,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.IsReadOnlyProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.IsReadOnlyProperty.Name).IsEqualTo(nameof(RichTextBox.IsReadOnly));
    }

    /// <summary>Checks <c>IsTextSelectionEnabled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsTextSelectionEnabled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsTextSelectionEnabled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsTextSelectionEnabled,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.IsTextSelectionEnabledProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.IsTextSelectionEnabledProperty.Name).IsEqualTo(nameof(RichTextBox.IsTextSelectionEnabled));
    }

    /// <summary>Checks <c>TextWrapping</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextWrapping_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.OneOf(Enum.GetValues<global::Avalonia.Media.TextWrapping>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.TextWrapping = value;
                return EqualityComparer<global::Avalonia.Media.TextWrapping>.Default.Equals(
                    target.TextWrapping,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.TextWrappingProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.TextWrappingProperty.Name).IsEqualTo(nameof(RichTextBox.TextWrapping));
    }

    /// <summary>Checks <c>HorizontalScrollBarVisibility</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HorizontalScrollBarVisibility_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.OneOf(Enum.GetValues<global::Avalonia.Controls.Primitives.ScrollBarVisibility>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.HorizontalScrollBarVisibility = value;
                return EqualityComparer<global::Avalonia.Controls.Primitives.ScrollBarVisibility>.Default.Equals(
                    target.HorizontalScrollBarVisibility,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.HorizontalScrollBarVisibilityProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.HorizontalScrollBarVisibilityProperty.Name).IsEqualTo(nameof(RichTextBox.HorizontalScrollBarVisibility));
    }

    /// <summary>Checks <c>VerticalScrollBarVisibility</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task VerticalScrollBarVisibility_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.OneOf(Enum.GetValues<global::Avalonia.Controls.Primitives.ScrollBarVisibility>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.VerticalScrollBarVisibility = value;
                return EqualityComparer<global::Avalonia.Controls.Primitives.ScrollBarVisibility>.Default.Equals(
                    target.VerticalScrollBarVisibility,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.VerticalScrollBarVisibilityProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.VerticalScrollBarVisibilityProperty.Name).IsEqualTo(nameof(RichTextBox.VerticalScrollBarVisibility));
    }

    /// <summary>Checks <c>CaretBrush</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CaretBrush_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CaretBrush = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.CaretBrush,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.CaretBrushProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.CaretBrushProperty.Name).IsEqualTo(nameof(RichTextBox.CaretBrush));
    }

    /// <summary>Checks <c>SelectionBrush</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectionBrush_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SelectionBrush = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.SelectionBrush,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.SelectionBrushProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.SelectionBrushProperty.Name).IsEqualTo(nameof(RichTextBox.SelectionBrush));
    }

    /// <summary>Checks <c>Watermark</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Watermark_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Watermark = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.Watermark,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.WatermarkProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.WatermarkProperty.Name).IsEqualTo(nameof(RichTextBox.Watermark));
    }

    /// <summary>Checks <c>IsFormattingEnabled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsFormattingEnabled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsFormattingEnabled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsFormattingEnabled,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.IsFormattingEnabledProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.IsFormattingEnabledProperty.Name).IsEqualTo(nameof(RichTextBox.IsFormattingEnabled));
    }

    /// <summary>Checks <c>IsDocumentEnabled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsDocumentEnabled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsDocumentEnabled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsDocumentEnabled,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.IsDocumentEnabledProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.IsDocumentEnabledProperty.Name).IsEqualTo(nameof(RichTextBox.IsDocumentEnabled));
    }

    /// <summary>Checks <c>IsDragDropEnabled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsDragDropEnabled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsDragDropEnabled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsDragDropEnabled,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.IsDragDropEnabledProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.IsDragDropEnabledProperty.Name).IsEqualTo(nameof(RichTextBox.IsDragDropEnabled));
    }

    /// <summary>Checks <c>EditMode</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EditMode_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.OneOf(Enum.GetValues<RichTextEditMode>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.EditMode = value;
                return EqualityComparer<RichTextEditMode>.Default.Equals(
                    target.EditMode,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.EditModeProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.EditModeProperty.Name).IsEqualTo(nameof(RichTextBox.EditMode));
    }

    /// <summary>Checks <c>IsRichClipboardEnabled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsRichClipboardEnabled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsRichClipboardEnabled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsRichClipboardEnabled,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.IsRichClipboardEnabledProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.IsRichClipboardEnabledProperty.Name).IsEqualTo(nameof(RichTextBox.IsRichClipboardEnabled));
    }

    /// <summary>Checks <c>IsImagePasteEnabled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsImagePasteEnabled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsImagePasteEnabled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsImagePasteEnabled,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.IsImagePasteEnabledProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.IsImagePasteEnabledProperty.Name).IsEqualTo(nameof(RichTextBox.IsImagePasteEnabled));
    }

    /// <summary>Checks <c>IsImageDropEnabled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsImageDropEnabled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsImageDropEnabled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsImageDropEnabled,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.IsImageDropEnabledProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.IsImageDropEnabledProperty.Name).IsEqualTo(nameof(RichTextBox.IsImageDropEnabled));
    }

    /// <summary>Checks <c>MaxDroppedTextFileBytes</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaxDroppedTextFileBytes_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.Long[0, Largest],
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.MaxDroppedTextFileBytes = value;
                return EqualityComparer<long>.Default.Equals(
                    target.MaxDroppedTextFileBytes,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.MaxDroppedTextFileBytesProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.MaxDroppedTextFileBytesProperty.Name).IsEqualTo(nameof(RichTextBox.MaxDroppedTextFileBytes));
    }

    /// <summary>Checks <c>SelectionStart</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectionStart_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox { Text = new('a', Largest) }),
            Gen.Int[0, Largest],
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SelectionStart = value;
                return EqualityComparer<int>.Default.Equals(
                    target.SelectionStart,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.SelectionStartProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.SelectionStartProperty.Name).IsEqualTo(nameof(RichTextBox.SelectionStart));
    }

    /// <summary>Checks <c>SelectionEnd</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectionEnd_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox { Text = new('a', Largest) }),
            Gen.Int[0, Largest],
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SelectionEnd = value;
                return EqualityComparer<int>.Default.Equals(
                    target.SelectionEnd,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.SelectionEndProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.SelectionEndProperty.Name).IsEqualTo(nameof(RichTextBox.SelectionEnd));
    }

    /// <summary>Checks <c>CaretIndex</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CaretIndex_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox { Text = new('a', Largest) }),
            Gen.Int[0, Largest],
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CaretIndex = value;
                return EqualityComparer<int>.Default.Equals(
                    target.CaretIndex,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.CaretIndexProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.CaretIndexProperty.Name).IsEqualTo(nameof(RichTextBox.CaretIndex));
    }

    /// <summary>Checks <c>TrackChanges</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TrackChanges_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.TrackChanges = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.TrackChanges,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.TrackChangesProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.TrackChangesProperty.Name).IsEqualTo(nameof(RichTextBox.TrackChanges));
    }

    /// <summary>Checks <c>RevisionAuthor</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RevisionAuthor_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new RichTextBox()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.RevisionAuthor = value;
                return EqualityComparer<string>.Default.Equals(
                    target.RevisionAuthor,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(RichTextBox.RevisionAuthorProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextBox.RevisionAuthorProperty.Name).IsEqualTo(nameof(RichTextBox.RevisionAuthor));
    }
}
