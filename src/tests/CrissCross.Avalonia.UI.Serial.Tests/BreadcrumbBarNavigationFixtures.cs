// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using CsCheck;
using Splat;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
using CrissCross.Reactive.Avalonia.UI.Controls;
using ReactiveUI.Binding.Reactive;
#else
using CrissCross.Avalonia;
using CrissCross.Avalonia.UI.Controls;
using ReactiveUI;
using ReactiveUI.Binding;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the breadcrumb bar navigation tests share.</summary>
internal static class BreadcrumbBarNavigationFixtures
{
    /// <summary>The number of views shown by two requests.</summary>
    internal const int TwoViews = 2;

    /// <summary>The parameter passed with a navigation.</summary>
    internal const string Parameter = "parameter";

    /// <summary>The ways of moving.</summary>
    internal enum Move
    {
        /// <summary>By type.</summary>
        Type = 0,

        /// <summary>By type and contract.</summary>
        Contract = 1,

        /// <summary>With a parameter.</summary>
        Parameter = 2,

        /// <summary>With a title.</summary>
        Title = 3,

        /// <summary>Back one.</summary>
        Back = 4,

        /// <summary>Back with a parameter.</summary>
        BackWithParameter = 5,

        /// <summary>By a type argument.</summary>
        Typed = 6,

        /// <summary>By a type argument and contract.</summary>
        TypedContract = 7,

        /// <summary>By a type argument, with a parameter.</summary>
        TypedParameter = 8,

        /// <summary>By a type argument, with a title.</summary>
        TypedTitle = 9,
    }

    /// <summary>Drives a new bar and a list of titles with the same steps.</summary>
    /// <param name="host">The host name.</param>
    /// <param name="steps">The operation and which page it uses.</param>
    /// <returns><see langword="true"/> when the titles always agree.</returns>
    internal static bool Follows(string host, Drawn<int, bool>[] steps)
    {
        var bar = new BreadcrumbBar();
        if (!Refuses(() => bar.NavigateTo(typeof(PageViewModel))) || !Refuses(() => _ = bar.NavigateBack()))
        {
            return false;
        }

        bar.SetupNavigation(host);
        var model = new List<Type>();
        foreach (var (kind, details) in steps)
        {
            var type = details ? typeof(DetailsViewModel) : typeof(PageViewModel);
            var reached = Step(bar, (Move)kind, type);
            if (reached is not null)
            {
                Cut(model, reached);
            }

            if (GetTitles(bar) != string.Join('/', model.ConvertAll(static t => t.Name)))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Makes a locator that knows the views of these tests, which navigation by view model needs.</summary>
    /// <returns>The locator.</returns>
    internal static DefaultViewLocator MappedViews()
    {
        var locator = new DefaultViewLocator();
        locator.Map<PageViewModel, PageView>();
        locator.Map<DetailsViewModel, DetailsView>();
        return locator;
    }

    /// <summary>Removes the views and view models these tests register.</summary>
    internal static void UnregisterViews()
    {
        AppLocator.CurrentMutable.UnregisterAll<PageViewModel>();
        AppLocator.CurrentMutable.UnregisterAll<DetailsViewModel>();
        AppLocator.CurrentMutable.UnregisterAll<IViewFor<PageViewModel>>();
        AppLocator.CurrentMutable.UnregisterAll<IViewFor<DetailsViewModel>>();
    }

    /// <summary>Moves the bar one way.</summary>
    /// <param name="bar">The bar.</param>
    /// <param name="move">How to move.</param>
    /// <param name="type">The page asked for when moving forward.</param>
    /// <returns>The page reached, or <see langword="null"/> when there was nowhere to go back to.</returns>
    internal static Type? Step(BreadcrumbBar bar, Move move, Type type)
    {
        if (move == Move.Back)
        {
            return bar.NavigateBack()?.GetType();
        }

        if (move == Move.BackWithParameter)
        {
            return bar.NavigateBack(Parameter)?.GetType();
        }

        if (move >= Move.Typed)
        {
            if (type == typeof(DetailsViewModel))
            {
                StepTyped<DetailsViewModel>(bar, move);
            }
            else
            {
                StepTyped<PageViewModel>(bar, move);
            }
        }
        else if (move == Move.Type)
        {
            bar.NavigateTo(type);
        }
        else if (move == Move.Contract)
        {
            bar.NavigateTo(type, null);
        }
        else if (move == Move.Parameter)
        {
            bar.NavigateTo(type, null, Parameter);
        }
        else
        {
            bar.NavigateTo(type, null, null, type.Name);
        }

        return type;
    }

    /// <summary>Moves the bar forward by a type argument.</summary>
    /// <typeparam name="TViewModel">The page asked for.</typeparam>
    /// <param name="bar">The bar.</param>
    /// <param name="move">How to move.</param>
    internal static void StepTyped<TViewModel>(BreadcrumbBar bar, Move move)
        where TViewModel : class, IRxObject
    {
        var request = new NavigationKeyRequest<TViewModel>();
        if (move == Move.TypedContract)
        {
            request.Options.Contract = null;
        }
        else if (move == Move.TypedParameter)
        {
            request.Options.Parameter = Parameter;
        }

        if (move == Move.TypedTitle)
        {
            bar.NavigateTo(request, typeof(TViewModel).Name);
        }
        else
        {
            bar.NavigateTo(request);
        }
    }

    /// <summary>Cuts the trail back to a page on it, or adds the page.</summary>
    /// <param name="trail">The trail.</param>
    /// <param name="page">The page reached.</param>
    internal static void Cut(List<Type> trail, Type page)
    {
        var index = trail.IndexOf(page);
        if (index < 0)
        {
            trail.Add(page);
            return;
        }

        trail.RemoveRange(index + 1, trail.Count - index - 1);
    }

    /// <summary>Determines whether an action is refused because no host is named.</summary>
    /// <param name="action">The action.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    internal static bool Refuses(Action action)
    {
        try
        {
            action();
            return false;
        }
        catch (InvalidOperationException)
        {
            return true;
        }
    }

    /// <summary>Joins the titles of the breadcrumbs.</summary>
    /// <param name="bar">The breadcrumb bar.</param>
    /// <returns>The titles, separated by slashes.</returns>
    internal static string GetTitles(BreadcrumbBar bar)
    {
        var titles = new List<object?>();
        foreach (var item in bar.Items)
        {
            titles.Add(((BreadcrumbBarItem)item!).Content);
        }

        return string.Join('/', titles);
    }

    /// <summary>The view model navigated to.</summary>
    internal sealed class PageViewModel : RxObject;

    /// <summary>A second view model to navigate to.</summary>
    internal sealed class DetailsViewModel : RxObject;

    /// <summary>The view of <see cref="PageViewModel"/>.</summary>
    internal sealed class PageView : Control, IViewFor<PageViewModel>
    {
        /// <summary>Gets or sets the view model.</summary>
        public PageViewModel? ViewModel { get; set; }

        /// <inheritdoc/>
        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (PageViewModel?)value;
        }
    }

    /// <summary>The view of <see cref="DetailsViewModel"/>.</summary>
    internal sealed class DetailsView : Control, IViewFor<DetailsViewModel>
    {
        /// <summary>Gets or sets the view model.</summary>
        public DetailsViewModel? ViewModel { get; set; }

        /// <inheritdoc/>
        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (DetailsViewModel?)value;
        }
    }

    /// <summary>Exposes the protected parts of a navigation window.</summary>
    internal sealed class TestNavigationWindow : NavigationWindow
    {
        /// <summary>Initializes the window.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void InitializeForTest() => OnInitialized();

        /// <summary>Closes the window.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void CloseForTest() => OnClosed(EventArgs.Empty);
    }
}
