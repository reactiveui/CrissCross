// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using Library = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using Library = CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>PropertyGridLite</c>.</summary>
public sealed partial class PropertyGridLitePropertyTests
{
    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.PropertyGridLite();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.PropertyGridLite.InspectorStateProperty,
                        static held => held.InspectorState,
                        static (held, value) => held.InspectorState = value,
                        Registration.Part<PropertyGridState>()),
                    Registration.Shares(
                        control,
                        Library.PropertyGridLite.SearchTextProperty,
                        static held => held.SearchText,
                        static (held, value) => held.SearchText = value,
                        $"value {pick}"),
                    Registration.Shares(
                        control,
                        Library.PropertyGridLite.CommitChangesCommandProperty,
                        static held => held.CommitChangesCommand,
                        static (held, value) => held.CommitChangesCommand = value,
                        Registration.Command()),
                    Registration.Shares(
                        control,
                        Library.PropertyGridLite.ResetChangesCommandProperty,
                        static held => held.ResetChangesCommand,
                        static (held, value) => held.ResetChangesCommand = value,
                        Registration.Command()));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
