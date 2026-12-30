// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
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
    /// <summary>Checks registrations and accessors of the control hold the same values.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RegistrationsAndAccessors_ShareValues() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.PagedDocumentPresenter();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.PagedDocumentPresenter.DefaultFontSizeProperty,
                        static held => held.DefaultFontSize,
                        static (held, value) => held.DefaultFontSize = value,
                        (double)pick),
                    Registration.Shares(
                        control,
                        Library.PagedDocumentPresenter.PagePaddingProperty,
                        static held => held.PagePadding,
                        static (held, value) => held.PagePadding = value,
                        new(pick)),
                    Registration.Shares(
                        control,
                        Library.PagedDocumentPresenter.PageSizeProperty,
                        static held => held.PageSize,
                        static (held, value) => held.PageSize = value,
                        new(pick, pick)),
                    Registration.Shares(
                        control,
                        Library.PagedDocumentPresenter.PageSpacingProperty,
                        static held => held.PageSpacing,
                        static (held, value) => held.PageSpacing = value,
                        (double)pick),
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
