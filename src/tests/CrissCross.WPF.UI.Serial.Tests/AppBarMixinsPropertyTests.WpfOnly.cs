// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Windows;
using CsCheck;
using Window = System.Windows.Window;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;

#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>The checks of <c>AppBarMixins</c> that need WPF.</summary>
public sealed class AppBarMixinsPropertyTests
{
    /// <summary>The number of things that listen.</summary>
    private const int Owners = 3;

    /// <summary>The number of things a step may do: listen, leave or stop listening.</summary>
    private const int Actions = 3;

    /// <summary>The step that stops listening.</summary>
    private const int Stop = 2;

    /// <summary>The longest run of arrivals and departures tried.</summary>
    private const int LongestRun = 8;

    /// <summary>Verifies the oldest live owner answers, and a closed window or unloaded element stops listening.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Listeners_LiveAsLongAsTheirOwners()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[0, Owners - 1], Gen.Int[0, Actions - 1], Drawn.Of).Array[1, LongestRun].Sample(
                static steps =>
                {
                    var owners = new FrameworkElement?[Owners];
                    List<int> order = [];
                    var answered = -1;
                    var control = new AppBarStub();
                    foreach (var (index, action) in steps)
                    {
                        if (action == Stop)
                        {
                            (owners[index] as IHaveAppBar)?.StopAppBarListeners();
                            _ = order.Remove(index);
                        }
                        else if (action == Stop - 1)
                        {
                            Leave(owners[index]);
                            owners[index] = null;
                            _ = order.Remove(index);
                        }
                        else
                        {
                            var owner = owners[index] ??= index == 0 ? new ElementOwner() : new WindowOwner();
                            ((IHaveAppBar)owner).HideAppBarListener(() => answered = index);
                            if (!order.Contains(index))
                            {
                                order.Add(index);
                            }
                        }

                        answered = -1;
                        control.HideAppBar();
                        if (answered != (order.Count == 0 ? -1 : order[0]))
                        {
                            throw new InvalidOperationException($"Owner {answered} answered; listening, oldest first: {string.Join(',', order)}.");
                        }
                    }

                    Array.ForEach(owners, Leave);
                },
                iter: 40,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies every command reaches the first listener registered, and later listeners are ignored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Listeners_ReceiveTheCommands()
    {
        var bar = new AppBarStub();
        ObservableCollection<FrameworkElement> appLeft = [];
        ObservableCollection<FrameworkElement> appRight = [];
        ObservableCollection<FrameworkElement> navLeft = [];
        ObservableCollection<FrameworkElement> nav = [];
        ObservableCollection<FrameworkElement> menu = [];
        List<bool> shown = [];
        var hidden = 0;
        var sticky = false;

        bar.AppBarIsStickyListener(() => sticky, value => sticky = value);
        bar.AppBarLeftListener(() => appLeft);
        bar.AppBarRightListener(() => appRight);
        bar.NavBarLeftListener(() => navLeft);
        bar.NavBarListener(() => nav);
        bar.MainMenuListener(() => menu);
        bar.ShowAppBarListener(shown.Add);
        bar.HideAppBarListener(() => hidden++);

        // A second registration is ignored.
        bar.AppBarLeftListener(static () => []);
        bar.ShowAppBarListener(static _ => throw new InvalidOperationException());

        IControlAppBar control = bar;
        var holds = true;
        Gen.Bool.Sample(
            value =>
            {
                shown.Clear();
                var before = hidden;
                control.AppBarIsSticky(value);
                control.ShowAppBar(value);
                control.ShowAppBar();
                control.HideAppBar();
                holds &= control.AppBarIsSticky() == value && sticky == value
                    && shown.Count == 2 && shown[0] == value && !shown[1]
                    && hidden == before + 1;
            },
            iter: 20,
            threads: 1);

        await Assert.That(holds).IsTrue();
        await Assert.That(ReferenceEquals(control.AppBarLeft(), appLeft)).IsTrue();
        await Assert.That(ReferenceEquals(control.AppBarRight(), appRight)).IsTrue();
        await Assert.That(ReferenceEquals(control.NavBarLeft(), navLeft)).IsTrue();
        await Assert.That(ReferenceEquals(control.NavBar(), nav)).IsTrue();
        await Assert.That(ReferenceEquals(control.MainMenu(), menu)).IsTrue();

        // The listeners are global, so the next test must not find this bar still answering.
        bar.StopAppBarListeners();
        await Assert.That(control.AppBarLeft()).IsNull();
        await Assert.That(control.AppBarIsSticky()).IsNull();
    }

    /// <summary>Closes a window or reports an element unloaded.</summary>
    /// <param name="owner">The owner, or null.</param>
    private static void Leave(FrameworkElement? owner)
    {
        if (owner is Window window)
        {
            window.Close();
            return;
        }

        owner?.RaiseEvent(new(FrameworkElement.UnloadedEvent));
    }

    /// <summary>A window that listens.</summary>
    private sealed class WindowOwner : Window, IHaveAppBar
    {
        /// <inheritdoc/>
        public bool AppBarIsSticky { get; set; }
    }

    /// <summary>An element that listens.</summary>
    private sealed class ElementOwner : FrameworkElement, IHaveAppBar
    {
        /// <inheritdoc/>
        public bool AppBarIsSticky { get; set; }
    }
}
