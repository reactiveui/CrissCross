// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif
using Border = Avalonia.Controls.Border;
using Grid = Avalonia.Controls.Grid;
using StackPanel = Avalonia.Controls.StackPanel;
using TextBlock = Avalonia.Controls.TextBlock;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the navigation service history tests share.</summary>
internal static class NavigationServiceHistoryPropertyFixtures
{
    /// <summary>The number of pages in the menu.</summary>
    internal const int Pages = 4;

    /// <summary>The number of kinds of operation.</summary>
    internal const int Kinds = 8;

    /// <summary>The most operations in one run.</summary>
    internal const int Operations = 16;

    /// <summary>What one step does.</summary>
    internal enum Operation
    {
        /// <summary>Navigates by page type.</summary>
        Type = 0,

        /// <summary>Navigates by page type with a data context.</summary>
        TypeWithData = 1,

        /// <summary>Navigates by the tag of a menu item.</summary>
        Tag = 2,

        /// <summary>Navigates by the identifier of a menu item with a data context.</summary>
        IdWithData = 3,

        /// <summary>Navigates within a hierarchy.</summary>
        Hierarchy = 4,

        /// <summary>Goes back.</summary>
        Back = 5,

        /// <summary>Goes forward.</summary>
        Forward = 6,

        /// <summary>Forgets the journal.</summary>
        Clear = 7,
    }

    /// <summary>Gets the page types, in menu order.</summary>
    internal static IReadOnlyList<Type> PageTypes => [typeof(Border), typeof(TextBlock), typeof(StackPanel), typeof(Grid)];

    /// <summary>Gives a service its parts and checks it then has them.</summary>
    /// <param name="service">The service.</param>
    /// <returns><see langword="true"/> when nothing is refused any more.</returns>
    internal static bool HasParts(ExposedService service)
    {
        var view = new NavigationView();
        service.SetPageService(new Pager());
        service.SetNavigationControl(view);
        return !IsRefused(service.RequireControl) && !IsRefused(service.RequirePages) && ReferenceEquals(service.GetNavigationControl(), view);
    }

    /// <summary>Determines whether an action is refused for a missing part.</summary>
    /// <param name="action">The action.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    internal static bool IsRefused(Action action)
    {
        try
        {
            action();
            return false;
        }
        catch (ArgumentNullException)
        {
            return true;
        }
    }

    /// <summary>Runs operations on a service and the model.</summary>
    /// <param name="serviceFirst">Whether the page service is set before the control.</param>
    /// <param name="steps">The operations.</param>
    /// <returns><see langword="true"/> when they always agree.</returns>
    internal static bool Follows(bool serviceFirst, Drawn<int, int, bool>[] steps)
    {
        var run = new Run(serviceFirst);
        foreach (var (kind, page, cancel) in steps)
        {
            if (!run.Apply(kind, page, cancel) || !run.Agrees())
            {
                return false;
            }
        }

        return run.Agrees();
    }

    /// <summary>A service which shows its guards.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedService")]
    internal sealed class ExposedService() : NavigationService(new Pager())
    {
        /// <summary>Requires a control.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void RequireControl() => ThrowIfNavigationControlIsNull();

        /// <summary>Requires a page service.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void RequirePages() => ThrowIfPageServiceIsNull();
    }

    /// <summary>Makes a new page of the type asked for, as a page service and as a service provider.</summary>
    [System.Diagnostics.DebuggerDisplay("Pager")]
    internal sealed class Pager : IPageService, IServiceProvider
    {
        /// <inheritdoc/>
        public T? GetPage<T>(PageNavigationRequest<T> request)
            where T : class => GetPage(request.PageType) as T;

        /// <inheritdoc/>
        public Control? GetPage(Type pageType)
        {
            if (pageType == typeof(Border))
            {
                return new Border();
            }

            if (pageType == typeof(TextBlock))
            {
                return new TextBlock();
            }

            return pageType == typeof(StackPanel) ? new StackPanel() : new Grid();
        }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public object? GetService(Type serviceType) => GetPage(serviceType);
    }

    /// <summary>One view driven through the service, beside its model.</summary>
    [System.Diagnostics.DebuggerDisplay("Run: {_index}")]
    internal sealed class Run
    {
        /// <summary>The event a change of selection raises.</summary>
        private const string Selection = "selection";

        /// <summary>The view.</summary>
        private readonly NavigationView _view = new();

        /// <summary>The service.</summary>
        private readonly NavigationService _service = new(new Pager());

        /// <summary>The menu items.</summary>
        private readonly NavigationViewItem[] _items = new NavigationViewItem[Pages];

        /// <summary>The pages of the journal.</summary>
        private readonly List<int> _journal = [];

        /// <summary>The events heard since the last operation.</summary>
        private readonly List<string> _heard = [];

        /// <summary>The events the model expects.</summary>
        private readonly List<string> _expected = [];

        /// <summary>The place in the journal.</summary>
        private int _index = -1;

        /// <summary>The page shown, or -1.</summary>
        private int _current = -1;

        /// <summary>Whether the next navigation is cancelled.</summary>
        private bool _cancel;

        /// <summary>Initializes a new instance of the <see cref="Run"/> class.</summary>
        /// <param name="serviceFirst">Whether the page service is set before the control.</param>
        internal Run(bool serviceFirst)
        {
            for (var i = 0; i < Pages; i++)
            {
                _items[i] = new(PageTypes[i]) { TargetPageTag = $"tag{i}" };
                _ = _view.MenuItems.Add(_items[i]);
            }

            _view.Navigating += (_, e) =>
            {
                e.Cancel = _cancel;
                _heard.Add($"navigating {e.Page.GetType().Name}");
            };
            _view.Navigated += (_, e) => _heard.Add($"navigated {e.Page.GetType().Name}");
            _view.SelectionChanged += (_, _) => _heard.Add(Selection);
            _view.BackRequested += (_, _) => _heard.Add("back");
            if (serviceFirst)
            {
                _service.SetPageService(new Pager());
                _service.SetNavigationControl(_view);
            }
            else
            {
                _service.SetNavigationControl(_view);
                _service.SetPageService(new Pager());
            }
        }

        /// <summary>Runs one operation on both.</summary>
        /// <param name="kind">The operation.</param>
        /// <param name="page">The page asked for.</param>
        /// <param name="cancel">Whether to cancel it.</param>
        /// <returns><see langword="true"/> when the service answered as the model does.</returns>
        internal bool Apply(int kind, int page, bool cancel)
        {
            _cancel = cancel;
            _heard.Clear();
            _expected.Clear();
            var data = new object();
            var type = PageTypes[page];
            return (Operation)kind switch
            {
                Operation.Type => _service.Navigate(type) == Go(page),
                Operation.TypeWithData => _service.Navigate(type, data) == Go(page) && HasData(data, page),
                Operation.Tag => _service.Navigate($"tag{page}") == Go(page),
                Operation.IdWithData => _service.Navigate(_items[page].Id, data) == Go(page) && HasData(data, page),
                Operation.Hierarchy => (cancel ? _service.NavigateWithHierarchy(type) : _service.NavigateWithHierarchy(type, data)) == Go(page),
                Operation.Back => _service.GoBack() == Back(),
                Operation.Forward => _service.GoForward() == Forward(),
                _ => IsCleared(),
            };
        }

        /// <summary>Compares the view with the model.</summary>
        /// <returns><see langword="true"/> when they agree.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal bool Agrees() => Every.One(
            _current < 0 || (_view.Content?.GetType() == PageTypes[_current] && ReferenceEquals(_view.SelectedItem, _items[_current])),
            _view.IsBackEnabled == (_index > 0),
            _heard.SequenceEqual(_expected),
            ReferenceEquals(_service.GetNavigationControl(), _view));

        /// <summary>Determines whether the page shown was given a data context.</summary>
        /// <param name="data">The data context.</param>
        /// <param name="page">The page asked for.</param>
        /// <returns><see langword="true"/> when it was, or nothing was shown.</returns>
        private bool HasData(object data, int page) =>
            _cancel || _current != page || _view.Content is not Control shown || !_heard.Contains(Selection) || ReferenceEquals(shown.DataContext, data);

        /// <summary>Forgets the journal of both.</summary>
        /// <returns><see langword="true"/>.</returns>
        private bool IsCleared()
        {
            _view.ClearJournal();
            _journal.Clear();
            _index = -1;
            return true;
        }

        /// <summary>Shows a page in the model.</summary>
        /// <param name="page">The page.</param>
        /// <returns><see langword="true"/> when it is shown.</returns>
        private bool Show(int page)
        {
            if (_current == page)
            {
                return false;
            }

            _expected.Add($"navigating {PageTypes[page].Name}");
            if (_cancel)
            {
                return false;
            }

            _expected.Add($"navigated {PageTypes[page].Name}");
            _expected.Add(Selection);
            _current = page;
            return true;
        }

        /// <summary>Navigates to a new place in the model, dropping what was ahead.</summary>
        /// <param name="page">The page.</param>
        /// <returns><see langword="true"/> when it moved.</returns>
        private bool Go(int page)
        {
            if (!Show(page))
            {
                return false;
            }

            _journal.RemoveRange(_index + 1, _journal.Count - _index - 1);
            _journal.Add(page);
            _index = _journal.Count - 1;
            return true;
        }

        /// <summary>Goes back in the model.</summary>
        /// <returns><see langword="true"/> when it moved.</returns>
        private bool Back()
        {
            if (_index <= 0)
            {
                return false;
            }

            _expected.Add("back");
            var moved = Show(_journal[_index - 1]);
            _index -= moved ? 1 : 0;
            return moved;
        }

        /// <summary>Goes forward in the model.</summary>
        /// <returns><see langword="true"/> when it moved.</returns>
        private bool Forward()
        {
            var moved = _index >= 0 && _index < _journal.Count - 1 && Show(_journal[_index + 1]);
            _index += moved ? 1 : 0;
            return moved;
        }
    }
}
