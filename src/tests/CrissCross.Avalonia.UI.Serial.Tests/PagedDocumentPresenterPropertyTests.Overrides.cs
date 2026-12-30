// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using Library = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using Library = CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>PagedDocumentPresenter</c>.</summary>
public sealed partial class PagedDocumentPresenterPropertyTests
{
    /// <summary>Checks the control never asks for more than the room offered.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task MeasureOverride_StaysInsideTheRoom() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.PagedDocumentPresenter();
                var room = new global::Avalonia.Size(pick * Registration.Greatest, pick);
                control.Measure(room);
                var wanted = control.DesiredSize;
                return wanted.Width >= 0 && wanted.Width <= room.Width && wanted.Height >= 0 && wanted.Height <= room.Height;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet1() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.PagedDocumentPresenter();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.PagedDocumentPresenter.DocumentProperty,
                        static held => held.Document,
                        static (held, value) => held.Document = value,
                        Registration.Part<Library.FlowDocument>()),
                    Registration.Shares(
                        control,
                        Library.PagedDocumentPresenter.PageSizeProperty,
                        static held => held.PageSize,
                        static (held, value) => held.PageSize = value,
                        new(pick, pick)),
                    Registration.Shares(
                        control,
                        Library.PagedDocumentPresenter.PagePaddingProperty,
                        static held => held.PagePadding,
                        static (held, value) => held.PagePadding = value,
                        new(pick)),
                    Registration.Shares(
                        control,
                        Library.PagedDocumentPresenter.PageSpacingProperty,
                        static held => held.PageSpacing,
                        static (held, value) => held.PageSpacing = value,
                        (double)pick),
                    Registration.Shares(
                        control,
                        Library.PagedDocumentPresenter.DefaultFontSizeProperty,
                        static held => held.DefaultFontSize,
                        static (held, value) => held.DefaultFontSize = value,
                        (double)pick));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet2() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.PagedDocumentPresenter();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.PagedDocumentPresenter.DefaultForegroundProperty,
                        static held => held.DefaultForeground,
                        static (held, value) => held.DefaultForeground = value,
                        Registration.Brush(pick)),
                    Registration.Shares(
                        control,
                        Library.PagedDocumentPresenter.DefaultFontFamilyProperty,
                        static held => held.DefaultFontFamily,
                        static (held, value) => held.DefaultFontFamily = value,
                        new($"Family {pick}")),
                    Registration.Shares(
                        control,
                        Library.PagedDocumentPresenter.SelectionStartProperty,
                        static held => held.SelectionStart,
                        static (held, value) => held.SelectionStart = value,
                        pick),
                    Registration.Shares(
                        control,
                        Library.PagedDocumentPresenter.SelectionEndProperty,
                        static held => held.SelectionEnd,
                        static (held, value) => held.SelectionEnd = value,
                        pick),
                    Registration.Shares(
                        control,
                        Library.PagedDocumentPresenter.CaretIndexProperty,
                        static held => held.CaretIndex,
                        static (held, value) => held.CaretIndex = value,
                        pick));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet3() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.PagedDocumentPresenter();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.PagedDocumentPresenter.ShowCaretProperty,
                        static held => held.ShowCaret,
                        static (held, value) => held.ShowCaret = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.PagedDocumentPresenter.SelectionBrushProperty,
                        static held => held.SelectionBrush,
                        static (held, value) => held.SelectionBrush = value,
                        Registration.Brush(pick)),
                    Registration.Shares(
                        control,
                        Library.PagedDocumentPresenter.CaretBrushProperty,
                        static held => held.CaretBrush,
                        static (held, value) => held.CaretBrush = value,
                        Registration.Brush(pick)),
                    Registration.Shares(
                        control,
                        Library.PagedDocumentPresenter.ResourceLimitsProperty,
                        static held => held.ResourceLimits,
                        static (held, value) => held.ResourceLimits = value,
                        Registration.Part<ControlResourceLimits>()));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
