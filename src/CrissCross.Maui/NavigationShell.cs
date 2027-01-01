// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading;
using ReactiveUI;
using Splat;

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui;
#else
namespace CrissCross.Maui;
#endif

/// <summary>Hosts MAUI shell navigation for routed view models.</summary>
/// <seealso cref="Shell" />
/// <seealso cref="ISetNavigation" />
/// <seealso cref="IViewModelRoutedViewHost" />
/// <seealso cref="IUseNavigation" />
[System.Diagnostics.DebuggerDisplay("NavigationShell: {CanNavigateBack}")]
public partial class NavigationShell
    : Shell,
        ISetNavigation,
        IResolvedViewModelRoutedViewHost,
        IRoutedNavigationHistorySurface,
        IUseNavigation,
        IDisposable
{
    /// <summary>Identifies the <see cref="CanNavigateBack"/> bindable property. Its default value is <c>false</c>.</summary>
    public static readonly BindableProperty CanNavigateBackProperty = BindableProperty.Create(
        nameof(CanNavigateBack),
        typeof(bool?),
        typeof(NavigationShell),
        false);

    /// <summary>Identifies the <see cref="Name"/> bindable property. A change registers this shell as a navigation host
    /// under the new name only, and a blank name removes it. A null name becomes an empty string.</summary>
    public static readonly BindableProperty NameProperty = BindableProperty.Create(
        nameof(Name),
        typeof(string),
        typeof(NavigationShell),
        string.Empty,
        BindingMode.Default,
        propertyChanged: static (bindable, _, _) => NameChanged(bindable),
        coerceValue: static (_, value) => value ?? string.Empty); // The engine looks its host up by name.

    /// <summary>Identifies the <see cref="NavigateBackIsEnabled"/> bindable property. Its default value is <c>true</c>.</summary>
    public static readonly BindableProperty NavigateBackIsEnabledProperty = BindableProperty.Create(
        nameof(NavigateBackIsEnabled),
        typeof(bool?),
        typeof(NavigationShell),
        true);

    /// <summary>Identifies the <see cref="MaximumHistoryDepth"/> bindable property. Its default value is <c>null</c>.</summary>
    public static readonly BindableProperty MaximumHistoryDepthProperty = BindableProperty.Create(
        nameof(MaximumHistoryDepth),
        typeof(int?),
        typeof(NavigationShell),
        null,
        propertyChanged: static (shell, _, value) => ((NavigationShell)shell).Engine.MaximumHistoryDepth = (int?)value);

    /// <summary>Stores event and routed navigation subscriptions created by this shell.</summary>
    private readonly List<IDisposable> _subscriptions = [];

    /// <summary>The views the history has let go, whose pages leave the stack once it has moved.</summary>
    private readonly List<object> _released = [];

    /// <summary>What changes while this shell moves the platform stack.</summary>
    private ShellState _state;

    /// <summary>Set to a value other than zero once disposal starts.</summary>
    private int _disposedValue;

    /// <summary>Stores whether setup has run for the current name.</summary>
    private int _isSetup;

    /// <summary>Stores whether the shell navigation events are subscribed.</summary>
    private int _isListening;

    /// <summary>Initializes a new instance of the <see cref="NavigationShell"/> class with the application's view locator.</summary>
    public NavigationShell() => ViewLocator = AppLocator.Current.GetService<IViewLocator>();

    /// <summary>Gets or sets a value indicating whether the history holds an earlier view model to go back to.</summary>
    /// <value><c>true</c> if the shell can navigate back; otherwise, <c>false</c>. The shell updates the value after navigation.</value>
    public bool? CanNavigateBack
    {
        get => (bool?)GetValue(CanNavigateBackProperty);
        set => SetValue(CanNavigateBackProperty, value);
    }

    /// <summary>Gets an observable that reports whether the shell can navigate back.</summary>
    /// <value>
    /// An observable that sends the value of <see cref="CanNavigateBack"/> after each update by the shell.
    /// </value>
    public IObservable<bool?> CanNavigateBackObservable => Engine.CanNavigateBackObservable;

    /// <summary>Gets an observable that reports the current view model.</summary>
    /// <value>
    /// An observable of view models. The shell updates its history and shows the page when this observable sends a value.
    /// </value>
    public IObservable<INotifiyRoutableViewModel> CurrentViewModel => Engine.CurrentViewModel;

    /// <summary>Gets or sets the name of the navigation host.</summary>
    /// <value>
    /// The name that navigation requests use to find this shell. The default is an empty string. A change registers the
    /// shell as a host under the new name only. While the name is blank the shell is not a host and ignores requests.
    /// </value>
    public string Name
    {
        get => (string)GetValue(NameProperty);
        set => SetValue(NameProperty, value);
    }

    /// <summary>Gets or sets the host name used for navigation.</summary>
    /// <value>
    /// The same value as <see cref="Name"/>. Setting this property sets <see cref="Name"/>.
    /// </value>
    public string HostName
    {
        get => Name;
        set => Name = value;
    }

    /// <summary>Gets or sets a value indicating whether back navigation is allowed.</summary>
    /// <value>
    ///   <c>true</c> if <see cref="NavigateBack"/> may go back; otherwise, <c>false</c> or null. The default is <c>true</c>.
    ///   When the value is <c>false</c>, <see cref="Refresh"/> also removes older history entries.
    /// </value>
    public bool? NavigateBackIsEnabled
    {
        get => (bool?)GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <summary>Gets or sets the most entries this shell keeps in its history, the one on screen included.</summary>
    /// <value>The limit, or null, the default, to follow <see cref="RoutedNavigationEngine.DefaultMaximumHistoryDepth"/>.
    /// Zero or less keeps every entry. A new limit applies from the next navigation.</value>
    public int? MaximumHistoryDepth
    {
        get => (int?)GetValue(MaximumHistoryDepthProperty);
        set => SetValue(MaximumHistoryDepthProperty, value);
    }

    /// <summary>Gets the navigation history as a list of view model types.</summary>
    /// <value>
    /// The view model types, oldest first. The last entry is the most recent.
    /// </value>
    public ObservableCollection<Type?> NavigationStack => Engine.NavigationStack;

    /// <summary>Gets a value indicating whether the shell still needs its navigation setup.</summary>
    /// <value>
    ///   <c>true</c> if the routed shell subscriptions are not marked as set up; otherwise, <c>false</c>.
    /// </value>
    public bool RequiresSetup => Volatile.Read(ref _isSetup) == 0;

    /// <summary>Gets or sets the view locator that finds the view for a view model.</summary>
    /// <value>
    /// The view locator. The constructor takes it from the application locator. When it is null, the shell cannot resolve a view.
    /// </value>
    public IViewLocator? ViewLocator { get; set; }

    /// <inheritdoc/>
    bool IRoutedNavigationSurface.HasContent => CurrentPage is not null;

    /// <summary>Shows the current view if no page is shown. When back navigation is disabled, it also keeps only the latest history entry.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Refresh()
    {
        Engine.Refresh();
        RemoveReleasedPages();
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void IRoutedNavigationSurface.Show(IViewFor view, NavigationType navigationType) => _ = GotoPageAsync(view, navigationType);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void IRoutedNavigationHistorySurface.ReleaseViews(IReadOnlyList<IViewFor> views) => _released.AddRange(views);

    /// <inheritdoc/>
    void IRoutedNavigationSurface.UpdateBackState(bool hasPreviousEntry) => CanNavigateBack = hasPreviousEntry;

    /// <inheritdoc/>
    IRxObject? IRoutedNavigationSurface.ResolveBackViewModel(Type? viewModelType, IRxObject? recorded) =>
        AppLocator.Current.GetService(viewModelType) as IRxObject ?? recorded;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    IViewFor? IRoutedNavigationSurface.ResolveBackView(IRxObject viewModel, IViewFor? recorded) => recorded;

    /// <summary>Removes this shell from the navigation hosts and releases its subscriptions.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Chooses how the platform stack moves to show a view.</summary>
    /// <param name="historyCount">The number of entries in the navigation history.</param>
    /// <param name="navigationType">The direction of the navigation.</param>
    /// <param name="targetIsPushed">Whether the page to show is one of the pages above the root.</param>
    /// <returns>The stack operation.</returns>
    /// <remarks>Once the history has dropped its oldest entries, the oldest entry left is a pushed page rather than the
    /// root page, so going back to it pops one page.</remarks>
    internal static PageStackOperation ChoosePageOperation(int historyCount, NavigationType navigationType, bool targetIsPushed)
    {
        var isBack = navigationType == NavigationType.Back;
        if (historyCount == 1 && !(isBack && targetIsPushed))
        {
            return PageStackOperation.PopToRoot;
        }

        return isBack ? PageStackOperation.Pop : PageStackOperation.Push;
    }

    /// <summary>Chooses the pages to take off the platform stack: those of the views the history has let go.</summary>
    /// <typeparam name="T">The page type.</typeparam>
    /// <param name="stack">The platform stack, with the root first and the page on screen last.</param>
    /// <param name="released">The views no history entry holds any more.</param>
    /// <returns>The stacked pages that are one of those views, matched by reference. The root and the page on screen are
    /// never chosen.</returns>
    internal static List<T> PagesToRemove<T>(IReadOnlyList<T?> stack, IReadOnlyList<object> released)
        where T : class
    {
        List<T> pages = [];
        for (var i = 1; i < stack.Count - 1; i++)
        {
            if (stack[i] is { } page && IsAmong(page, released))
            {
                pages.Add(page);
            }
        }

        return pages;
    }

    /// <summary>Gives the page on screen the active view model when it already holds one of the same type.</summary>
    /// <param name="currentPage">The page on screen.</param>
    /// <param name="active">The active view model.</param>
    /// <remarks>A page with no view model, or with one of another type, keeps what it has.</remarks>
    internal static void ReplaceViewModel(object? currentPage, IRxObject? active)
    {
        if (currentPage is not IViewFor view || active is null || view.ViewModel?.GetType() != active.GetType())
        {
            return;
        }

        view.ViewModel = active;
    }

    /// <summary>Shows the current view as a page by popping to the root, popping, or pushing, then assigns the active view model.</summary>
    /// <param name="view">The view to show.</param>
    /// <param name="navigationType">Whether to push or pop.</param>
    /// <returns>A task that completes when navigation finishes. A shell with no items moves no page.</returns>
    internal async Task GotoPageAsync(IViewFor view, NavigationType navigationType)
    {
        if (ToPage(view) is not { } page)
        {
            RemoveReleasedPages();
            return;
        }

        _state = _state with { IsHostNavigating = true };

        // A shell with no items has no stack, and MAUI throws when asked to move it. The flag stays set for the event
        // the shell raises when it gets its first item, because the history already holds this request.
        if (Navigation.NavigationStack is not { } stack)
        {
            RemoveReleasedPages();
            return;
        }

        var animated = page is not INavigationAnimationPreference { AnimatesNavigation: false };
        var operation = ChoosePageOperation(NavigationStack.Count, navigationType, IsPushed(stack, page));
        await (operation switch
        {
            PageStackOperation.PopToRoot => Navigation.PopToRootAsync(animated),
            PageStackOperation.Pop => Navigation.PopAsync(animated),

            // MAUI refuses a page that already has a parent, so a view shown again while stacked stays where it is.
            _ when page.Parent is not null => Task.CompletedTask,
            _ => Navigation.PushAsync(page, animated),
        });

        RemoveReleasedPages();

        // A shell in a window raises its events before the task completes, and none when the stack does not move.
        // A shell that is not in a window yet raises them later, so those events still need the flag.
        _state = _state with { IsHostNavigating = _state.IsHostNavigating && Window is null };

        ReplaceViewModel(CurrentPage, Engine.ActiveViewModel);
    }

    /// <summary>Treats an object as a MAUI page.</summary>
    /// <param name="item">The object to convert.</param>
    /// <returns>The object as a <see cref="Page"/>, or null if it is not a page.</returns>
    protected static Page? ToPage(object item) => item as Page;

    /// <summary>Releases the resources of the shell. Only the first call that releases managed resources has any effect.</summary>
    /// <param name="disposing"><c>true</c> to unregister the host and release managed resources; <c>false</c> to release nothing.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing || Interlocked.Exchange(ref _disposedValue, 1) != 0)
        {
            return;
        }

        foreach (var subscription in _subscriptions)
        {
            subscription.Dispose();
        }

        _subscriptions.Clear();
        Engine.Dispose();
    }

    /// <summary>Moves the navigation host registration of a shell to its new name.</summary>
    /// <param name="bindable">The object whose name changed. The method ignores objects that are not a
    /// <see cref="NavigationShell"/>, and disposed shells.</param>
    private static void NameChanged(BindableObject bindable)
    {
        if (bindable is not NavigationShell ns || Volatile.Read(ref ns._disposedValue) != 0)
        {
            return;
        }

        // The engine listens for requests under one name, so it leaves the old one and is set up again for the new one.
        ns.Engine.Unregister();
        Volatile.Write(ref ns._isSetup, 0);

        // Registering a blank name would set up the shell before MAUI applies the generated name, which throws.
        if (string.IsNullOrWhiteSpace(ns.Name))
        {
            return;
        }

        ns.SetMainNavigationHost(ns);
    }

    /// <summary>Checks whether a page is one of the released views.</summary>
    /// <param name="page">The page.</param>
    /// <param name="released">The released views.</param>
    /// <returns>Whether it is.</returns>
    private static bool IsAmong(object page, IReadOnlyList<object> released)
    {
        for (var i = 0; i < released.Count; i++)
        {
            if (ReferenceEquals(page, released[i]))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Checks whether a page is on the platform stack above the root.</summary>
    /// <param name="stack">The platform stack, with the root first.</param>
    /// <param name="page">The page.</param>
    /// <returns>Whether it is.</returns>
    private static bool IsPushed(IReadOnlyList<Page> stack, Page page)
    {
        for (var i = 1; i < stack.Count; i++)
        {
            if (ReferenceEquals(stack[i], page))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Takes the pages of the views the history has let go off the platform stack.</summary>
    private void RemoveReleasedPages()
    {
        if (_released.Count != 0 && Navigation.NavigationStack is { } stack)
        {
            foreach (var page in PagesToRemove(stack, _released))
            {
                Navigation.RemovePage(page);
            }
        }

        _released.Clear();
    }
}
