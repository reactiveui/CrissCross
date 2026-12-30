// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using CsCheck;
using Border = Avalonia.Controls.Border;
using Label = Avalonia.Controls.Label;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks a navigation view keeps its page sources and its history through any sequence of calls.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
[System.Diagnostics.DebuggerDisplay("NavigationViewStatePropertyTests")]
public sealed class NavigationViewStatePropertyTests
{
    /// <summary>The longest sequence of calls.</summary>
    private const int LongestSequence = 14;

    /// <summary>The number of random sequences.</summary>
    private const int Sequences = 200;

    /// <summary>A call made on the view.</summary>
    private enum Call
    {
        /// <summary>Sets the service provider.</summary>
        SetServiceProvider = 0,

        /// <summary>Sets the page service.</summary>
        SetPageService = 1,

        /// <summary>Navigates to a page.</summary>
        Navigate = 2,

        /// <summary>Goes back.</summary>
        GoBack = 3,

        /// <summary>Goes forward.</summary>
        GoForward = 4,

        /// <summary>Forgets the history.</summary>
        ClearJournal = 5,
    }

    /// <summary>Checks the view against a model of two page sources, a history and the page shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Calls_FollowAModel() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, (int)Call.ClearJournal], Gen.Bool, Drawn.Of).Array[0, LongestSequence]
            .Sample(Follows, iter: Sequences, threads: 1)).ThrowsNothing();

    /// <summary>Makes the calls on a view and on the model.</summary>
    /// <param name="calls">The calls, and which of two sources or pages each uses.</param>
    /// <returns><see langword="true"/> when the view always agreed with the model.</returns>
    private static bool Follows(Drawn<int, bool>[] calls)
    {
        var view = new NavigationView();
        _ = view.MenuItems.Add(new NavigationViewItem("Text", typeof(Label)));
        _ = view.MenuItems.Add(new NavigationViewItem(nameof(Border), typeof(Border)));
        var model = new Model();
        foreach (var (call, second) in calls)
        {
            if (!model.Agrees(view, (Call)call, second))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>What the view should remember.</summary>
    private sealed class Model
    {
        /// <summary>The pages visited: false for the first page and true for the second.</summary>
        private readonly List<bool> _history = [];

        /// <summary>The position in the history.</summary>
        private int _position = -1;

        /// <summary>The page shown, if any.</summary>
        private bool? _current;

        /// <summary>The source that made the page shown.</summary>
        private string? _shownSource;

        /// <summary>The name of the service provider, once set.</summary>
        private string? _provider;

        /// <summary>The name of the page service, once set.</summary>
        private string? _pages;

        /// <summary>Gets whether there is an earlier page.</summary>
        private bool CanGoBack => _position > 0;

        /// <summary>Gets whether there is a later page.</summary>
        private bool CanGoForward => _position >= 0 && _position < _history.Count - 1;

        /// <summary>Makes a call on the view and on the model.</summary>
        /// <param name="view">The view.</param>
        /// <param name="call">The call.</param>
        /// <param name="second">Which of two sources or pages to use.</param>
        /// <returns><see langword="true"/> when the view agrees afterwards.</returns>
        public bool Agrees(NavigationView view, Call call, bool second)
        {
            var agrees = call switch
            {
                Call.Navigate => Moves(() => view.Navigate(second ? typeof(Border) : typeof(Label)), second, _position, record: true),
                Call.GoBack => CanGoBack ? Moves(view.GoBack, _history[_position - 1], _position - 1, record: false) : !view.GoBack(),
                Call.GoForward => CanGoForward ? Moves(view.GoForward, _history[_position + 1], _position + 1, record: false) : !view.GoForward(),
                _ => Changes(view, call, second),
            };

            var shown = view.Content is Control control ? control.Tag as string : null;
            return agrees && shown == _shownSource && view.CanGoBack == CanGoBack && view.CanGoForward == CanGoForward;
        }

        /// <summary>Makes a call that shows no page.</summary>
        /// <param name="view">The view.</param>
        /// <param name="call">The call.</param>
        /// <param name="second">Which of two sources to use.</param>
        /// <returns>Always <see langword="true"/>.</returns>
        private bool Changes(NavigationView view, Call call, bool second)
        {
            if (call == Call.SetServiceProvider)
            {
                _provider = second ? "second provider" : "first provider";
                view.SetServiceProvider(new Pages(_provider));
            }
            else if (call == Call.SetPageService)
            {
                _pages = second ? "second pages" : "first pages";
                view.SetPageService(new Pages(_pages));
            }
            else
            {
                view.ClearJournal();
                _history.Clear();
                _position = -1;
            }

            return true;
        }

        /// <summary>Makes a call that shows a page.</summary>
        /// <param name="move">The call.</param>
        /// <param name="page">The page it should show.</param>
        /// <param name="position">The history position it moves to.</param>
        /// <param name="record">Whether the page is added to the history.</param>
        /// <returns><see langword="true"/> when the call did what the model says.</returns>
        private bool Moves(Func<bool> move, bool page, int position, bool record)
        {
            if (_current == page)
            {
                return !move();
            }

            if ((_provider ?? _pages) is not { } source)
            {
                try
                {
                    _ = move();
                    return false;
                }
                catch (InvalidOperationException)
                {
                    return true;
                }
            }

            if (record)
            {
                _history.RemoveRange(position + 1, _history.Count - position - 1);
                _history.Add(page);
                position = _history.Count - 1;
            }

            _position = position;
            _current = page;
            _shownSource = source;
            return move();
        }
    }

    /// <summary>Makes pages marked with its name.</summary>
    /// <param name="name">The name.</param>
    private sealed class Pages(string name) : IServiceProvider, IPageService
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public object? GetService(Type serviceType) => GetPage(serviceType);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T? GetPage<T>(PageNavigationRequest<T> request)
            where T : class => GetPage(typeof(T)) as T;

        /// <inheritdoc/>
        public Control? GetPage(Type pageType) => pageType == typeof(Label) ? new Label { Tag = name } : new Border { Tag = name };
    }
}
