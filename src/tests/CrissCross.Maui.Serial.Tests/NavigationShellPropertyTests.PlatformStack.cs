// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.Maui.Controls;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui;
#else
using CrissCross.Maui;
#endif

using static CrissCross.Maui.Tests.NavigationShellDoubles;

namespace CrissCross.Maui.Tests;

/// <summary>Checks the platform stack when the app pushes pages of its own and shows a view again.</summary>
public sealed partial class NavigationShellPropertyTests
{
    /// <summary>The runs of the mixed property.</summary>
    private const int MixedRuns = 200;

    /// <summary>A way of changing the pages of a shell.</summary>
    internal enum PageStep
    {
        /// <summary>Show a new view through the shell.</summary>
        Show = 0,

        /// <summary>Show a view that is already on the stack once more.</summary>
        ShowAgain = 1,

        /// <summary>Show a new view and forget the history.</summary>
        Reset = 2,

        /// <summary>Go back through the shell.</summary>
        Back = 3,

        /// <summary>The app pushes a page that has a view model, which the history records.</summary>
        PushWithViewModel = 4,

        /// <summary>The app pushes a page with no view model yet, which takes the active one and is recorded.</summary>
        PushWithoutViewModel = 5,

        /// <summary>The app pushes a view that never has a view model, which the history does not record.</summary>
        PushUnrecorded = 6,

        /// <summary>Change the history limit.</summary>
        Limit = 7,
    }

    /// <summary>Verifies only the pages of dropped history entries leave the stack, whatever else the app has pushed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LimitedHistory_RemovesOnlyThePagesOfDroppedEntries()
    {
        var original = RoutedNavigationEngine.DefaultMaximumHistoryDepth;
        try
        {
            await Gen.Select(
                    Gen.Select(Gen.Enum<PageStep>(), Gen.Int[0, LargestDepth], static (step, value) => new PageChange(step, value)).Array[1, MostMoves],
                    Gen.Int[0, LargestDepth],
                    Drawn.Of)
                .SampleAsync(FollowsStack, iter: MixedRuns, threads: 1);
        }
        finally
        {
            RoutedNavigationEngine.DefaultMaximumHistoryDepth = original;
        }
    }

    /// <summary>Drives a shell and a list model with the same steps.</summary>
    /// <param name="steps">The steps.</param>
    /// <param name="depth">The history limit at the start.</param>
    /// <returns>Whether the shell always agreed with the model.</returns>
    private static async Task<bool> FollowsStack(PageChange[] steps, int depth)
    {
        RoutedNavigationEngine.DefaultMaximumHistoryDepth = depth;
        StackModel model = new(depth);
        foreach (var (step, value) in steps)
        {
            await model.Apply(step, value);
            if (!model.Agrees())
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>A view that never takes a view model, so the history never records it.</summary>
    private sealed class UnrecordedPage : ContentPage, IViewFor
    {
        /// <inheritdoc/>
        object? IViewFor.ViewModel
        {
            get => null;
            set => _ = value;
        }
    }

    /// <summary>A shell beside plain lists of its history and platform stack.</summary>
    private sealed class StackModel
    {
        /// <summary>The root page.</summary>
        private readonly ContentPage _root = new();

        /// <summary>The shell under test.</summary>
        private readonly NavigationShell _shell;

        /// <summary>The views of the history, oldest first.</summary>
        private readonly List<Page> _history = [];

        /// <summary>The pages above the root.</summary>
        private readonly List<Page> _stack = [];

        /// <summary>The history limit.</summary>
        private int _limit;

        /// <summary>Whether a view model is on screen, which a page pushed without one takes.</summary>
        private bool _hasViewModel;

        /// <summary>Initializes a new instance of the <see cref="StackModel"/> class.</summary>
        /// <param name="limit">The history limit.</param>
        internal StackModel(int limit)
        {
            _limit = limit;
            _shell = ShellHarness.CreateShownShell(_root).Shell;
        }

        /// <summary>Applies a step to the shell and the lists.</summary>
        /// <param name="step">The step.</param>
        /// <param name="value">The limit, or which view to show again.</param>
        /// <returns>A task representing the step.</returns>
        internal async Task Apply(PageStep step, int value)
        {
            switch (step)
            {
                case PageStep.Limit:
                    {
                        _limit = value;
                        RoutedNavigationEngine.DefaultMaximumHistoryDepth = value;
                        break;
                    }

                case PageStep.Back:
                    {
                        Back();
                        break;
                    }

                case PageStep.Show or PageStep.Reset:
                    {
                        Show(new(), step == PageStep.Reset);
                        break;
                    }

                case PageStep.ShowAgain:
                    {
                        ShowAgain(value);
                        break;
                    }

                default:
                    {
                        await Push(step);
                        break;
                    }
            }
        }

        /// <summary>Compares the shell with the lists.</summary>
        /// <returns>Whether the platform stack, the page on screen and the history length are as listed.</returns>
        internal bool Agrees()
        {
            var stack = _shell.Navigation.NavigationStack;
            if (stack.Count != _stack.Count + 1 || _shell.NavigationStack.Count != _history.Count)
            {
                return false;
            }

            for (var i = 0; i < _stack.Count; i++)
            {
                if (!ReferenceEquals(stack[i + 1], _stack[i]))
                {
                    return false;
                }
            }

            return ReferenceEquals(_shell.CurrentPage, _stack.Count == 0 ? _root : _stack[_stack.Count - 1]);
        }

        /// <summary>Shows a view through the shell.</summary>
        /// <param name="page">The view.</param>
        /// <param name="reset">Whether to forget the history.</param>
        private void Show(TestPage page, bool reset)
        {
            _hasViewModel = true;
            if (reset)
            {
                _history.Clear();
                _shell.NavigateAndReset(new(new TestViewModel(), page, null, null, NavigationType.New));
            }
            else
            {
                _shell.Navigate(new(new TestViewModel(), page, null, null, NavigationType.New));
            }

            var dropped = Record(page);
            if (_history.Count == 1)
            {
                _stack.Clear();
                return;
            }

            // MAUI stacks a page once, so a view shown again stays where it is.
            if (!_stack.Contains(page))
            {
                _stack.Add(page);
            }

            Drop(dropped);
        }

        /// <summary>Shows a view of the history that the stack holds, when there is one.</summary>
        /// <param name="choice">Which view.</param>
        private void ShowAgain(int choice)
        {
            var shown = _stack.FindAll(page => page is TestPage && _history.Contains(page));
            if (shown.Count == 0)
            {
                return;
            }

            Show((TestPage)shown[choice % shown.Count], reset: false);
        }

        /// <summary>Pushes a page as the app would.</summary>
        /// <param name="step">The kind of page.</param>
        /// <returns>A task representing the push.</returns>
        private async Task Push(PageStep step)
        {
            Page page = step switch
            {
                PageStep.PushWithViewModel => new TestPage { ViewModel = new() },
                PageStep.PushWithoutViewModel => new TestPage(),
                _ => new UnrecordedPage(),
            };
            var recorded = step == PageStep.PushWithViewModel || (step == PageStep.PushWithoutViewModel && _hasViewModel);
            await _shell.Navigation.PushAsync(page);
            _stack.Add(page);
            if (!recorded)
            {
                return;
            }

            _hasViewModel = true;
            Drop(Record(page));
        }

        /// <summary>Goes back through the shell.</summary>
        private void Back()
        {
            _ = _shell.NavigateBack();
            if (_history.Count <= 1)
            {
                return;
            }

            _history.RemoveAt(_history.Count - 1);
            if (_history.Count == 1 && !_stack.Contains(_history[0]))
            {
                _stack.Clear();
            }
            else if (_stack.Count > 0)
            {
                _stack.RemoveAt(_stack.Count - 1);
            }
        }

        /// <summary>Adds a view to the listed history.</summary>
        /// <param name="page">The view.</param>
        /// <returns>The views the limit dropped.</returns>
        private List<Page> Record(Page page)
        {
            _history.Add(page);
            var excess = Math.Max(0, _history.Count - Kept(_limit));
            var dropped = _history.GetRange(0, excess);
            _history.RemoveRange(0, excess);
            return dropped;
        }

        /// <summary>Takes each dropped view off the listed stack, unless a newer entry holds it or it is on screen.</summary>
        /// <param name="dropped">The views the limit dropped.</param>
        private void Drop(List<Page> dropped)
        {
            foreach (var view in dropped)
            {
                var index = _stack.IndexOf(view);
                if (index >= 0 && index < _stack.Count - 1 && !_history.Contains(view))
                {
                    _stack.RemoveAt(index);
                }
            }
        }
    }
}
