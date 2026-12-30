// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Avalonia;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using NavigationControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
using NavigationControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl;
#endif
using static CrissCross.Avalonia.UI.Tests.ControlEdgePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ProcessValueIndicator</c>.</summary>
public sealed partial class ProcessValueIndicatorPropertyTests
{
    /// <summary>Checks the direct properties of a value indicator read what its members say.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ProcessValueIndicator_DirectPropertiesReadItsMembers()
    {
        Gen.Int[-Farthest, Farthest].Sample(
            static value =>
            {
                var indicator = new ProcessValueIndicator { State = new("Level", value, string.Empty, 0, Farthest) };
                var expected = Math.Clamp(value, 0, Farthest) / (double)Farthest;
                return Math.Abs(indicator.GetValue(ProcessValueIndicator.NormalizedValueProperty) - expected) < Tolerance
                    && indicator.GetValue(ProcessValueIndicator.HasValidValueProperty);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new ProcessValueIndicator().GetValue(ProcessValueIndicator.HasValidValueProperty)).IsFalse();
    }
}
