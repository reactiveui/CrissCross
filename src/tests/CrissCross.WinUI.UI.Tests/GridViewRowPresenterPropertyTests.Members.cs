// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Windows.Foundation;
#if REACTIVE_SHIM
using CrissCrossGridView = CrissCross.Reactive.WinUI.UI.Controls.GridView;
using GridViewHeaderRowPresenter = CrissCross.Reactive.WinUI.UI.Controls.GridViewHeaderRowPresenter;
using GridViewRowPresenter = CrissCross.Reactive.WinUI.UI.Controls.GridViewRowPresenter;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCrossGridView = CrissCross.WinUI.UI.Controls.GridView;
using GridViewHeaderRowPresenter = CrissCross.WinUI.UI.Controls.GridViewHeaderRowPresenter;
using GridViewRowPresenter = CrissCross.WinUI.UI.Controls.GridViewRowPresenter;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>GridViewRowPresenter</c>.</summary>
public sealed partial class GridViewRowPresenterPropertyTests
{
    /// <summary>The view set through the dependency property is the view of the presenter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewProperty_HoldsTheView() =>
        await Assert.That(await UiProperty.Sample(
            static () => new GridViewRowPresenter(),
            Gen.Bool,
            static (presenter, shown) =>
            {
                var view = shown ? new CrissCrossGridView() : null;
                presenter.SetValue(GridViewRowPresenter.ViewProperty, view);
                return ReferenceEquals(presenter.View, view) && ReferenceEquals(presenter.Columns, view?.Columns);
            })).IsTrue();

    /// <summary>A presenter without a view asks for no room and takes the room it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MeasureOverrideAndArrangeOverride_NeedNoRoomWithoutAView() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Int[0, 500], Gen.Int[0, 500], Gen.Bool, Drawn.Of),
            static (_, input) =>
            {
                var (width, height, header) = input;
                Microsoft.UI.Xaml.Controls.Panel presenter = header ? new GridViewHeaderRowPresenter() : new GridViewRowPresenter();
                presenter.Measure(new(width, height));
                presenter.Arrange(new(0D, 0D, width, height));
                return presenter.DesiredSize.Width == 0F && presenter.DesiredSize.Height == 0F;
            })).IsTrue();
}
