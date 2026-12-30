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

/// <summary>Tests for <c>CircularGauge</c>.</summary>
public sealed partial class CircularGaugePropertyTests
{
    /// <summary>Checks a template with none of the expected parts can be applied again and again.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Cultures]
    public async Task OnApplyTemplate_CopesWithATemplateWithoutParts() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.CircularGauge
                {
                    Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<Library.CircularGauge>(static (_, _) => new global::Avalonia.Controls.Border()),
                };
                using var host = new ControlHost(control);
                control.Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<Library.CircularGauge>(static (_, _) => new global::Avalonia.Controls.Panel());
                control.Width = pick;
                control.ApplyTemplate();
                return control.IsLoaded && Math.Abs(control.Width - pick) < double.Epsilon;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
