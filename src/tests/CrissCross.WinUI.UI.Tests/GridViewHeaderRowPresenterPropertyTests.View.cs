// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Subject = CrissCross.Reactive.WinUI.UI.Controls.GridViewHeaderRowPresenter;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Subject = CrissCross.WinUI.UI.Controls.GridViewHeaderRowPresenter;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the columns and the header clicks of <c>GridViewHeaderRowPresenter</c>.</summary>
public sealed partial class GridViewHeaderRowPresenterPropertyTests
{
    /// <summary>The columns are those of the view, and each click reaches the handlers with its header.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColumnsAndHeaderClick_FollowTheViewAndTheClicks() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Subject(),
            Gen.Select(Gen.Bool, Gen.Int[0, 5], Drawn.Of),
            static (presenter, input) =>
            {
                var (shown, clicks) = input;
                var view = shown ? new GridView() : null;
                presenter.View = view;
                List<object?> senders = [];
                presenter.HeaderClick += (sender, _) => senders.Add(sender);
                var header = new GridViewColumnHeader();
                for (var index = 0; index < clicks; index++)
                {
                    presenter.OnHeaderClick(header, new());
                }

                return ReferenceEquals(presenter.Columns, view?.Columns)
                    && senders.Count == clicks
                    && senders.TrueForAll(sender => ReferenceEquals(sender, header));
            })).IsTrue();
}
