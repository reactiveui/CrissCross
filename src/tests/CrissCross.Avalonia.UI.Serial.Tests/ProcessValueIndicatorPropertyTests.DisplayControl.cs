// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI.Controls;
using Arc = CrissCross.Reactive.Avalonia.UI.Controls.Arc;
#else
using CrissCross.Avalonia.UI.Controls;
using Arc = CrissCross.Avalonia.UI.Controls.Arc;
#endif
using static CrissCross.Avalonia.UI.Tests.DisplayControlPropertyFixtures;
using Size = Avalonia.Size;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ProcessValueIndicator</c>.</summary>
public sealed partial class ProcessValueIndicatorPropertyTests
{
    /// <summary>Checks an indicator shows its state once initialized, and a placeholder without one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ProcessValue_ShowsItsState()
    {
        Gen.Select(Gen.Int[0, Side], Gen.Bool, Drawn.Of).Sample(
            static (value, hasState) =>
            {
                const double top = 200;
                var indicator = new ExposedIndicator { State = hasState ? new("Level", value, "mm", 0, top) : null };
                indicator.Initialize();
                return Every.One(
                    indicator.Label == (hasState ? "Level" : "Process value"),
                    indicator.HasValidValue == hasState,
                    indicator.NormalizedValue.CompareTo(hasState ? value / top : 0) == 0,
                    indicator.Initializations == 1);
            },
            threads: 1);

        await Assert.That(new ProcessValueIndicator().HasValidValue).IsFalse();
    }
}
