// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
using C = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Appearance;
using C = CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.ControlThemePropertyFixtures;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ApplicationThemeManager</c>.</summary>
public sealed partial class ApplicationThemeManagerPropertyTests
{
    /// <summary>Checks each control is built from its theme in light, dark and high contrast.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Cultures]
    public async Task EveryControl_IsBuiltFromItsTheme()
    {
        await Assert.That(Failures()).IsEmpty();

        Gen.Select(Gen.Int[0, ControlThemePropertyFixtures.Controls().Length - 1], Gen.Int[0, 2], Drawn.Of).Sample(
            static (index, variant) => Describe(ControlThemePropertyFixtures.Controls()[index].Create, Variants()[variant]) == ControlThemePropertyFixtures.Controls()[index].Expected,
            iter: Samples,
            threads: 1);
    }
}
