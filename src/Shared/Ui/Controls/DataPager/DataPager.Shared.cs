// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using CrissCross.ControlRules;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Microsoft.UI.Xaml.Controls;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Controls;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Windows.Controls;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Windows.Controls;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class DataPager
{
    /// <summary>Property for <see cref="CurrentRequest"/>.</summary>
    public static readonly DependencyProperty CurrentRequestProperty = DependencyProperty.Register(
        nameof(CurrentRequest),
        typeof(PageRequest),
        typeof(DataPager),
        new(null));

    /// <summary>Property for <see cref="PageRequestCommand"/>.</summary>
    public static readonly DependencyProperty PageRequestCommandProperty = DependencyProperty.Register(
        nameof(PageRequestCommand),
        typeof(ICommand),
        typeof(DataPager),
        new(null));

    /// <summary>Property for <see cref="SortKey"/>.</summary>
    public static readonly DependencyProperty SortKeyProperty = DependencyProperty.Register(
        nameof(SortKey),
        typeof(string),
        typeof(DataPager),
        new(null));

    /// <summary>Property for <see cref="SortDescending"/>.</summary>
    public static readonly DependencyProperty SortDescendingProperty = DependencyProperty.Register(
        nameof(SortDescending),
        typeof(bool),
        typeof(DataPager),
        new(false));

    /// <summary>Property for <see cref="QueryState"/>.</summary>
    public static readonly DependencyProperty QueryStateProperty = DependencyProperty.Register(
        nameof(QueryState),
        typeof(SearchQueryState),
        typeof(DataPager),
        new(null));

    /// <summary>The command behind <see cref="FirstPageCommand"/>.</summary>
    private readonly StateCommand _firstPageCommand;

    /// <summary>The command behind <see cref="PreviousPageCommand"/>.</summary>
    private readonly StateCommand _previousPageCommand;

    /// <summary>The command behind <see cref="NextPageCommand"/>.</summary>
    private readonly StateCommand _nextPageCommand;

    /// <summary>The command behind <see cref="LastPageCommand"/>.</summary>
    private readonly StateCommand _lastPageCommand;

    /// <summary>Gets or sets the shared pagination state projected by the control.</summary>
    public PaginationState? PaginationState
    {
        get => (PaginationState?)GetValue(PaginationStateProperty);
        set => SetValue(PaginationStateProperty, value);
    }

    /// <summary>Gets or sets the latest page request emitted by the control.</summary>
    public PageRequest? CurrentRequest
    {
        get => (PageRequest?)GetValue(CurrentRequestProperty);
        set => SetValue(CurrentRequestProperty, value);
    }

    /// <summary>Gets or sets the command invoked when a page request is emitted.</summary>
    public ICommand? PageRequestCommand
    {
        get => (ICommand?)GetValue(PageRequestCommandProperty);
        set => SetValue(PageRequestCommandProperty, value);
    }

    /// <summary>Gets or sets the sort key included with emitted page requests.</summary>
    public string? SortKey
    {
        get => (string?)GetValue(SortKeyProperty);
        set => SetValue(SortKeyProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether emitted page requests sort descending.</summary>
    public bool SortDescending
    {
        get => (bool)GetValue(SortDescendingProperty);
        set => SetValue(SortDescendingProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the search/filter state snapshot included with emitted page requests.</summary>
    public SearchQueryState? QueryState
    {
        get => (SearchQueryState?)GetValue(QueryStateProperty);
        set => SetValue(QueryStateProperty, value);
    }

    /// <summary>Gets the command that requests the first page.</summary>
    public ICommand FirstPageCommand => _firstPageCommand;

    /// <summary>Gets the command that requests the previous page.</summary>
    public ICommand PreviousPageCommand => _previousPageCommand;

    /// <summary>Gets the command that requests the next page.</summary>
    public ICommand NextPageCommand => _nextPageCommand;

    /// <summary>Gets the command that requests the last page.</summary>
    public ICommand LastPageCommand => _lastPageCommand;

    /// <summary>Creates a request using the current page size, sort and filter settings.</summary>
    /// <param name="pageIndex">The zero-based page index. The method limits it to the known page range.</param>
    /// <returns>The request snapshot. Without pagination state, the page size is 20 and only negative indexes are clamped.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PageRequest CreateRequest(int pageIndex) =>
        PagingRules.CreateRequest(PaginationState, pageIndex, SortKey, SortDescending, QueryState);

    /// <summary>Updates the current request and runs the request command if the command accepts it.</summary>
    /// <param name="pageIndex">The requested zero-based page index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void MoveToPage(int pageIndex) =>
        CommandExecution.RecordAndExecute(this, CreateRequest(pageIndex), static (pager, request) => pager.CurrentRequest = request, PageRequestCommand);
}
