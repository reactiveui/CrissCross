// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
#endif
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>NavigationView</c>.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>The number of generated cases, each opening a window.</summary>
    private const int Cases = 15;

    /// <summary>The largest generated limit.</summary>
    private const int LargestLimit = 5;

    /// <summary>Verifies the view's journal forgets its oldest entry over random navigate, back, forward and clear.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Journal_FollowsAListThatForgetsTheOldest()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int Kinds = 4;
            const int Pages = 4;
            const int Longest = 30;
            Gen.Select(Gen.Int[1, LargestLimit], Gen.Int[0, (Kinds * Pages) - 1].Array[0, Longest], Drawn.Of)
                .Sample(
                    static (limit, steps) => InWindow(limit, scene =>
                    {
                        var model = new ForgetfulJournal(limit);
                        var shown = -1;
                        foreach (var step in steps)
                        {
                            if (!Agrees(scene.View, model, ref shown, step % Kinds, step / Kinds, scene.Items[step / Kinds].Id))
                            {
                                return false;
                            }
                        }

                        return true;
                    }),
                    iter: Cases,
                    threads: 1);
            return true;
        }
    }

    /// <summary>
    /// Verifies leaving a nested path again and again saves no more paths than the limit, and going back restores the
    /// newest one.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SavedPaths_StayWithinTheLimit()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const int MostRounds = 8;
            Gen.Select(Gen.Int[1, LargestLimit], Gen.Int[1, MostRounds], Drawn.Of).Sample(
                static (limit, rounds) => InWindow(limit, scene =>
                {
                    var home = scene.Items[0];
                    var nested = scene.Items[1];
                    var other = scene.Items[1 + 1];
                    Dictionary<INavigationViewItem, List<INavigationViewItem?[]>> history = [];
                    for (var round = 0; round < rounds; round++)
                    {
                        _ = scene.View.Navigate(home.Id);
                        _ = scene.View.NavigateWithHierarchy(nested.TargetPageType!);
                        _ = scene.View.Navigate(other.Id);
                        NavigationView.SavePath(history, [home, nested], other, limit);
                    }

                    var saved = history[nested].Count == Math.Min(rounds, limit);

                    // A journal of one entry has nowhere to go back to.
                    if (!scene.View.GoBack())
                    {
                        return saved && limit == 1;
                    }

                    var trail = scene.Trail();
                    return saved && trail.Count == 1 + 1 && trail[0] == home.Id && trail[1] == nested.Id;
                }),
                iter: Cases,
                threads: 1);
            return true;
        }
    }

    /// <summary>Applies one command to the view and to the model and compares them.</summary>
    /// <param name="view">The view.</param>
    /// <param name="model">The model.</param>
    /// <param name="shown">The page on screen.</param>
    /// <param name="kind">Navigate, back, forward or clear.</param>
    /// <param name="page">The page navigated to.</param>
    /// <param name="id">The item of that page.</param>
    /// <returns>True when they agree.</returns>
    private static bool Agrees(NavigationView view, ForgetfulJournal model, ref int shown, int kind, int page, string id)
    {
        var agreed = true;
        switch (kind)
        {
            case 0:
                {
                    var moved = view.Navigate(id);
                    agreed = moved == (page != shown);
                    if (moved)
                    {
                        model.Visit(page);
                        shown = page;
                    }

                    break;
                }

            case 1 or 1 + 1:
                {
                    var back = kind == 1;
                    var possible = back ? model.Back() : model.Forward();
                    agreed = (back ? view.GoBack() : view.GoForward()) == possible;
                    shown = possible ? model.Current : shown;
                    break;
                }

            default:
                {
                    view.ClearJournal();
                    model.Clear();
                    break;
                }
        }

        return agreed
            && view.CanGoBack == model.CanGoBack
            && view.CanGoForward == model.CanGoForward
            && view.IsBackEnabled == model.CanGoBack;
    }

    /// <summary>Shows a navigation scene with a history limit and runs work on it.</summary>
    /// <param name="limit">The history limit.</param>
    /// <param name="work">The work.</param>
    /// <returns>The work's result.</returns>
    private static bool InWindow(int limit, Func<NavigationScene, bool> work)
    {
        var scene = new NavigationScene();
        scene.View.ResourceLimits = new() { MaximumNavigationHistory = limit };
        var window = new Window { Content = scene.View };
        try
        {
            window.Show();
            return work(scene);
        }
        finally
        {
            window.Close();
        }
    }
}
