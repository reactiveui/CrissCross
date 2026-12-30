// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>GridViewHeaderRowPresenter</c>.</summary>
public sealed partial class GridViewHeaderRowPresenterPropertyTests
{
    /// <summary>The header row asks for a finite size and takes the size it is arranged in, for any view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MeasureOverrideAndArrangeOverrideAndViewProperty_GiveAFiniteSize() =>
        await Assert.That(await UiProperty.Sample(
            static () => new GridViewHeaderRowPresenter(),
            Gen.Select(Gen.Int[0, 800], Gen.Int[0, 800], Gen.Int[1, 200].Array[0, 4], Drawn.Of),
            static (row, input) =>
            {
                var (width, height, widths) = input;
                var view = new GridView();
                foreach (var column in widths)
                {
                    view.Columns.Add(new GridViewColumn { Width = column });
                }

                row.SetValue(GridViewHeaderRowPresenter.ViewProperty, view);
                row.Measure(new(width, height));
                var desired = row.DesiredSize;
                row.Arrange(new(0, 0, width, height));
                var arranged = row.RenderSize;
                return ReferenceEquals(row.GetValue(GridViewHeaderRowPresenter.ViewProperty), view)
                    && double.IsFinite(desired.Width) && double.IsFinite(desired.Height)
                    && double.IsFinite(arranged.Width) && double.IsFinite(arranged.Height);
            })).IsTrue();
}
