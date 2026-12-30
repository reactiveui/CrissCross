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

/// <summary>Properties of <see cref="PagedDocumentPresenter"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class PagedDocumentPresenterPropertyTests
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
                var target = new PagedDocumentPresenter();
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

        await Assert.That(static () => new PagedDocumentPresenter { PageSize = default }).Throws<ArgumentException>();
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
                var target = new PagedDocumentPresenter();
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

        await Assert.That(static () => new PagedDocumentPresenter { PagePadding = new(-1) }).Throws<ArgumentException>();
    }

    /// <summary>Checks only a finite spacing of zero or more is taken.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PageSpacing_TakesOnlyFiniteSpacingOfZeroOrMore()
    {
        Gen.OneOf(Gen.Double, Gen.Const(0D), Gen.Const(double.NaN), Gen.Const(double.PositiveInfinity)).Sample(
            static spacing =>
            {
                var target = new PagedDocumentPresenter();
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

        await Assert.That(static () => new PagedDocumentPresenter { PageSpacing = -1 }).Throws<ArgumentException>();
    }

    /// <summary>Checks only a finite size above zero is taken, and anything else is refused and changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultFontSize_TakesOnlyPositiveSizes()
    {
        Gen.OneOf(Gen.Double, Gen.Const(0D), Gen.Const(double.NaN), Gen.Const(double.PositiveInfinity)).Sample(
            static size =>
            {
                var target = new PagedDocumentPresenter();
                var before = target.DefaultFontSize;
                var isValid = double.IsFinite(size) && size > 0;
                try
                {
                    target.DefaultFontSize = size;
                }
                catch (ArgumentException)
                {
                    return !isValid && target.DefaultFontSize.CompareTo(before) == 0;
                }

                return isValid && target.DefaultFontSize.CompareTo(size) == 0;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(static () => new PagedDocumentPresenter { DefaultFontSize = 0 }).Throws<ArgumentException>();
    }

    /// <summary>Checks <c>Document</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Document_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PagedDocumentPresenter()),
            Gen.Const(static () => new FlowDocument()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Document = value;
                return EqualityComparer<FlowDocument?>.Default.Equals(
                    target.Document,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PagedDocumentPresenter.DocumentProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PagedDocumentPresenter.DocumentProperty.Name).IsEqualTo(nameof(PagedDocumentPresenter.Document));
    }

    /// <summary>Checks <c>DefaultForeground</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultForeground_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PagedDocumentPresenter()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.DefaultForeground = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.DefaultForeground,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PagedDocumentPresenter.DefaultForegroundProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PagedDocumentPresenter.DefaultForegroundProperty.Name).IsEqualTo(nameof(PagedDocumentPresenter.DefaultForeground));
    }

    /// <summary>Checks <c>DefaultFontFamily</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultFontFamily_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PagedDocumentPresenter()),
            Gen.OneOf("Inter", "Arial").Select(static value => new global::Avalonia.Media.FontFamily(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.DefaultFontFamily = value;
                return EqualityComparer<global::Avalonia.Media.FontFamily>.Default.Equals(
                    target.DefaultFontFamily,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PagedDocumentPresenter.DefaultFontFamilyProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PagedDocumentPresenter.DefaultFontFamilyProperty.Name).IsEqualTo(nameof(PagedDocumentPresenter.DefaultFontFamily));
    }

    /// <summary>Checks <c>SelectionStart</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectionStart_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PagedDocumentPresenter()),
            Gen.Int[0, Largest],
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SelectionStart = value;
                return EqualityComparer<int>.Default.Equals(
                    target.SelectionStart,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PagedDocumentPresenter.SelectionStartProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PagedDocumentPresenter.SelectionStartProperty.Name).IsEqualTo(nameof(PagedDocumentPresenter.SelectionStart));
    }

    /// <summary>Checks <c>SelectionEnd</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectionEnd_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PagedDocumentPresenter()),
            Gen.Int[0, Largest],
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SelectionEnd = value;
                return EqualityComparer<int>.Default.Equals(
                    target.SelectionEnd,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PagedDocumentPresenter.SelectionEndProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PagedDocumentPresenter.SelectionEndProperty.Name).IsEqualTo(nameof(PagedDocumentPresenter.SelectionEnd));
    }

    /// <summary>Checks <c>CaretIndex</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CaretIndex_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PagedDocumentPresenter()),
            Gen.Int[0, Largest],
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CaretIndex = value;
                return EqualityComparer<int>.Default.Equals(
                    target.CaretIndex,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PagedDocumentPresenter.CaretIndexProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PagedDocumentPresenter.CaretIndexProperty.Name).IsEqualTo(nameof(PagedDocumentPresenter.CaretIndex));
    }

    /// <summary>Checks <c>ShowCaret</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowCaret_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PagedDocumentPresenter()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ShowCaret = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.ShowCaret,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PagedDocumentPresenter.ShowCaretProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PagedDocumentPresenter.ShowCaretProperty.Name).IsEqualTo(nameof(PagedDocumentPresenter.ShowCaret));
    }

    /// <summary>Checks <c>SelectionBrush</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectionBrush_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PagedDocumentPresenter()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SelectionBrush = value;
                return EqualityComparer<global::Avalonia.Media.IBrush>.Default.Equals(
                    target.SelectionBrush,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PagedDocumentPresenter.SelectionBrushProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PagedDocumentPresenter.SelectionBrushProperty.Name).IsEqualTo(nameof(PagedDocumentPresenter.SelectionBrush));
    }

    /// <summary>Checks <c>CaretBrush</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CaretBrush_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new PagedDocumentPresenter()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CaretBrush = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.CaretBrush,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(PagedDocumentPresenter.CaretBrushProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(PagedDocumentPresenter.CaretBrushProperty.Name).IsEqualTo(nameof(PagedDocumentPresenter.CaretBrush));
    }
}
