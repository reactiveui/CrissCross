// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using static CrissCross.Reactive.WPF.UI.Tests.SnackbarPresenterPropertyTests;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using static CrissCross.WPF.UI.Tests.SnackbarPresenterPropertyTests;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the queue and closing behaviour of <c>SnackbarPresenter</c>.</summary>
public sealed class SnackbarPresenterPropertyTests
{
    /// <summary>The number of generated command lists. Each close waits for the hide transition.</summary>
    private const int Runs = 4;

    /// <summary>The longest generated command list.</summary>
    private const int LongestRun = 6;

    /// <summary>Verifies the order snackbars are shown in against a queue model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Queue_ShowsSnackbarsInOrder()
    {
        List<Drawn<int, int>[]> runs = [];
        Gen.Select(Gen.Int[0, (int)Command.CloseButton], Gen.Int[0, SnackbarCount - 1], Drawn.Of<int, int>)
            .Array[1, LongestRun]
            .Sample(runs.Add, iter: Runs, threads: 1);

        foreach (var run in runs)
        {
            await Assert.That(await FollowsTheModel(run)).IsTrue();
        }
    }

    /// <summary>Verifies unloading hides the snackbar at once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Unloading_HidesTheSnackbarAtOnce()
    {
        var presenter = new ExposedSnackbarPresenter();
        presenter.ExposedOnUnloaded();
        var snackbar = new Snackbar(presenter) { Timeout = TimeSpan.FromHours(1) };
        var closed = 0;
        snackbar.Closed += (_, _) => closed++;
        await snackbar.ShowAsync();
        var shown = snackbar.IsShown;
        presenter.RaiseEvent(new(System.Windows.FrameworkElement.UnloadedEvent));
        var hidden = !snackbar.IsShown && presenter.OnScreen is null;
        await presenter.HideCurrent();
        await Assert.That(shown).IsTrue();
        await Assert.That(hidden).IsTrue();
        await Assert.That(closed).IsEqualTo(1);
    }

    /// <summary>Runs commands against a presenter and checks it after each one.</summary>
    /// <param name="commands">The commands.</param>
    /// <returns>True when the presenter agreed with the model throughout.</returns>
    private static async Task<bool> FollowsTheModel(Drawn<int, int>[] commands)
    {
        var presenter = new ExposedSnackbarPresenter();
        var snackbars = new Snackbar[SnackbarCount];
        for (var i = 0; i < SnackbarCount; i++)
        {
            snackbars[i] = new(presenter) { Timeout = TimeSpan.FromHours(1) };
        }

        Snackbar? current = null;
        var waiting = new Queue<Snackbar>();
        var agreed = true;
        foreach (var (kind, index) in commands)
        {
            var snackbar = snackbars[index];
            switch ((Command)kind)
            {
                case Command.Queue:
                    {
                        await snackbar.ShowAsync();
                        if (current is null)
                        {
                            current = snackbar;
                        }
                        else
                        {
                            waiting.Enqueue(snackbar);
                        }

                        break;
                    }

                case Command.Now:
                    {
                        // Showing at once never finishes while the snackbar is up, so wait only for the old one to go.
                        _ = snackbar.ShowAsync(true);
                        if (current is not null)
                        {
                            await presenter.HideCurrent();
                        }

                        current = snackbar;
                        break;
                    }

                default:
                    {
                        if ((Command)kind == Command.CloseButton)
                        {
                            ((System.Windows.Input.ICommand)snackbar.TemplateButtonCommand).Execute(null);
                        }

                        await presenter.HideCurrent();
                        current = current is null || waiting.Count == 0 ? null : waiting.Dequeue();
                        break;
                    }
            }

            agreed &= ReferenceEquals(presenter.OnScreen, current) && presenter.Waiting.Count == waiting.Count;
            foreach (var candidate in snackbars)
            {
                agreed &= candidate.IsShown == ReferenceEquals(candidate, current);
            }
        }

        // Drain the presenter so it does not keep a display running.
        presenter.Waiting.Clear();
        await presenter.HideCurrent();
        return agreed;
    }
}
