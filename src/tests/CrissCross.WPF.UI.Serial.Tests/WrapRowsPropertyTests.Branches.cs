// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Takes both sides of the choices in <c>WrapRows</c>.</summary>
public sealed class WrapRowsPropertyTests
{
    /// <summary>A row with no items, or with no end, has no space to share out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Spacing_OfARowThatCannotBeShared_IsNothing()
    {
        const double width = 100D;
        const double item = 30D;
        const int fitting = 3;

        await Assert.That(WrapRows.Spacing(SpacingMode.Uniform, width, item, 0)).IsEqualTo(default(RowSpacing));
        await Assert.That(WrapRows.Spacing(SpacingMode.Uniform, double.PositiveInfinity, item, fitting)).IsEqualTo(default(RowSpacing));
        await Assert.That(WrapRows.Spacing(SpacingMode.Uniform, width, item, fitting)).IsNotEqualTo(default(RowSpacing));
    }
}
