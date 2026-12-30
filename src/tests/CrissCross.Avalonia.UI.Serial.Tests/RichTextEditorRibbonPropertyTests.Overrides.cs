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

/// <summary>Tests for <c>RichTextEditorRibbon</c>.</summary>
public sealed partial class RichTextEditorRibbonPropertyTests
{
    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.RichTextEditorRibbon();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.RichTextEditorRibbon.EditorProperty,
                        static held => held.Editor,
                        static (held, value) => held.Editor = value,
                        Registration.Part<Library.RichTextBox>()));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
