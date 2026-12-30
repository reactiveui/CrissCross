// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using CsCheck;
#if REACTIVELIST_REACTIVE
using Library = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using Library = CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>DataFilterPanel</c>.</summary>
public sealed partial class DataFilterPanelPropertyTests
{
    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet1() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.DataFilterPanel();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.DataFilterPanel.FilterStateProperty,
                        static held => held.FilterState,
                        static (held, value) => held.FilterState = value,
                        Registration.Part<DataFilterPanelState>()),
                    Registration.Shares(
                        control,
                        Library.DataFilterPanel.SearchTextProperty,
                        static held => held.SearchText,
                        static (held, value) => held.SearchText = value,
                        $"value {pick}"),
                    Registration.Shares(
                        control,
                        Library.DataFilterPanel.ResultCountProperty,
                        static held => held.ResultCount,
                        static (held, value) => held.ResultCount = value,
                        (int?)pick),
                    Registration.Shares(
                        control,
                        Library.DataFilterPanel.ApplyFiltersCommandProperty,
                        static held => held.ApplyFiltersCommand,
                        static (held, value) => held.ApplyFiltersCommand = value,
                        Registration.Command()),
                    Registration.Shares(
                        control,
                        Library.DataFilterPanel.ClearFiltersCommandProperty,
                        static held => held.ClearFiltersCommand,
                        static (held, value) => held.ClearFiltersCommand = value,
                        Registration.Command()));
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
                var control = new Library.DataFilterPanel();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.DataFilterPanel.AddFilterCommandProperty,
                        static held => held.AddFilterCommand,
                        static (held, value) => held.AddFilterCommand = value,
                        Registration.Command()),
                    Registration.Shares(
                        control,
                        Library.DataFilterPanel.RemoveFilterCommandProperty,
                        static held => held.RemoveFilterCommand,
                        static (held, value) => held.RemoveFilterCommand = value,
                        Registration.Command()));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
