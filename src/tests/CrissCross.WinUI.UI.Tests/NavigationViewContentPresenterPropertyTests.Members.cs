// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using NavigationViewContentPresenter = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewContentPresenter;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NavigationViewContentPresenter = CrissCross.WinUI.UI.Controls.NavigationViewContentPresenter;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>NavigationViewContentPresenter</c>.</summary>
public sealed partial class NavigationViewContentPresenterPropertyTests
{
    /// <summary>A shown page is announced before and after, a refused one is not shown, and nothing clears the content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowPageAndPageNavigatingAndPageNavigated_FollowTheModel() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Array[1, 5],
            static (_, steps) =>
            {
                const string Before = "before";
                var presenter = new NavigationViewContentPresenter();
                var seen = new List<string>();
                var refuse = false;
                presenter.PageNavigating += (_, args) =>
                {
                    seen.Add(Before);
                    args.Cancel = refuse;
                };
                presenter.PageNavigated += (_, _) => seen.Add("after");
                object? shown = null;
                foreach (var (clear, cancel) in steps)
                {
                    refuse = cancel;
                    seen.Clear();
                    var page = clear ? null : new Microsoft.UI.Xaml.Controls.Border();
                    var accepted = presenter.ShowPage(page);
                    var unaccepted = cancel ? new[] { Before } : [Before, "after"];
                    var expected = clear ? System.Array.Empty<string>() : unaccepted;
                    if (clear || !cancel)
                    {
                        shown = page;
                    }

                    if (accepted != (clear || !cancel) || !seen.SequenceEqual(expected) || !ReferenceEquals(presenter.Content, shown))
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
}
