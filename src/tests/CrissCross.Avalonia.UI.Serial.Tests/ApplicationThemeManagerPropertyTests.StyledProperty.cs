// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.StyledPropertyPropertyFixtures;
using Size = Avalonia.Size;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ApplicationThemeManager</c>.</summary>
public sealed partial class ApplicationThemeManagerPropertyTests
{
    /// <summary>Checks the owner, default, wiring and layout effect of each row, with generated values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Cultures]
    public async Task Rows_HoldTheirDefaultsAndEffects()
    {
        await Assert.That(Failures()).IsEmpty();

        Gen.Select(Gen.Int[0, StyledPropertyTable.Rows().Length - 1], Gen.Int[Least, Greatest], Drawn.Of).Sample(
            static (index, pick) => Fault(StyledPropertyTable.Rows()[index], pick) is null,
            iter: Samples,
            threads: 1);
    }
}
