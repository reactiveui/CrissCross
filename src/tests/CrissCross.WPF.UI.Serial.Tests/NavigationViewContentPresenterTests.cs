// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Threading;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using Border = System.Windows.Controls.Border;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Examples of who the content presenter tells about navigation.</summary>
public sealed class NavigationViewContentPresenterTests
{
    /// <summary>A listening page and a listening data context are each told once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NotifyContent_TellsThePageAndItsDataContext()
    {
        Listener context = new();
        Border page = new() { DataContext = context };
        var heard = 0;
        NavigationViewContentPresenter.NotifyContent(page, _ => heard++);
        NavigationViewContentPresenter.NotifyContent(context, static listener => listener.OnNavigatedTo());
        NavigationViewContentPresenter.NotifyContent(null, _ => heard++);
        await Assert.That(heard == 1 && context.Arrivals == 1).IsTrue();
    }

    /// <summary>A navigation view on screen, drawn by its own style, moves between pages without raising on the dispatcher.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownView_MovesBetweenPagesWithoutFailing()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            NavigationViewItem first = new("First", typeof(Border)) { TargetPageTag = "first" };
            NavigationViewItem second = new("Second", typeof(System.Windows.Controls.Grid)) { TargetPageTag = "second" };
            NavigationView view = new();
            _ = view.MenuItems.Add(first);
            _ = view.MenuItems.Add(second);
            System.Windows.Window window = new() { Content = view, ShowInTaskbar = false };
            List<string> failures = [];
            DispatcherUnhandledExceptionEventHandler record = (_, e) =>
            {
                failures.Add(e.Exception.Message);
                e.Handled = true;
            };
            window.Dispatcher.UnhandledException += record;
            try
            {
                window.Show();
                var moved = view.Navigate("first") && Pump() && view.Navigate("second") && Pump() && view.GoBack() && Pump();
                return failures.Count == 0 ? moved : throw new InvalidOperationException(string.Join(Environment.NewLine, failures));
            }
            finally
            {
                window.Close();
                window.Dispatcher.UnhandledException -= record;
            }
        }
    }

    /// <summary>A view that is asked to move before it is on screen moves without raising on the dispatcher.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HiddenView_MovesBetweenPagesWithoutFailing()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            NavigationScene scene = new();
            List<string> failures = [];
            DispatcherUnhandledExceptionEventHandler record = (_, e) =>
            {
                failures.Add(e.Exception.Message);
                e.Handled = true;
            };
            Dispatcher.CurrentDispatcher.UnhandledException += record;
            try
            {
                var moved = scene.View.Navigate("Home") && Pump() && scene.View.Navigate("Text") && Pump();
                return failures.Count == 0 ? moved : throw new InvalidOperationException(string.Join(Environment.NewLine, failures));
            }
            finally
            {
                Dispatcher.CurrentDispatcher.UnhandledException -= record;
            }
        }
    }

    /// <summary>A frame with a journal of its own keeps no way back once the handler has run.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FrameHandler_DropsTheEntryOfAFrameWithAJournal()
    {
        System.Windows.Controls.Frame frame = new() { JournalOwnership = System.Windows.Navigation.JournalOwnership.OwnsJournal };
        _ = frame.Navigate(new Border());
        _ = Pump();
        _ = frame.Navigate(new Border());
        _ = Pump();
        var before = frame.CanGoBack;
        NavigationView.NavigationFrameEventHandler.OnNavigated(frame, null!);
        await Assert.That(before && !frame.CanGoBack).IsTrue();
    }

    /// <summary>Runs what the dispatcher has queued, down to idle work.</summary>
    /// <returns>Always true, so a chain of steps can carry on.</returns>
    private static bool Pump()
    {
        Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.ApplicationIdle);
        return true;
    }

    /// <summary>Counts the arrivals it is told of.</summary>
    private sealed class Listener : INavigationAware
    {
        /// <summary>Gets the number of arrivals.</summary>
        public int Arrivals { get; private set; }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void OnNavigatedTo() => Arrivals++;

        /// <inheritdoc />
        public void OnNavigatedFrom()
        {
            // Only arrivals are counted.
        }
    }
}
