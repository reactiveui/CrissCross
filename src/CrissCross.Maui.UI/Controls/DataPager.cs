// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.ControlRules;
using Microsoft.Maui.Layouts;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>Represents a paging/navigation surface for local or remote MAUI data sources.</summary>
[System.Diagnostics.DebuggerDisplay("DataPager: {PaginationState}")]
public class DataPager : ContentView
{
    /// <summary>Bindable property for <see cref="PaginationState"/>.</summary>
    public static readonly BindableProperty PaginationStateProperty = BindableProperty.Create(
        nameof(PaginationState),
        typeof(PaginationState),
        typeof(DataPager),
        propertyChanged: static (bindable, _, _) => ((DataPager)bindable).ApplyState());

    /// <summary>Bindable property for <see cref="CurrentRequest"/>.</summary>
    public static readonly BindableProperty CurrentRequestProperty = BindableProperty.Create(
        nameof(CurrentRequest),
        typeof(PageRequest),
        typeof(DataPager));

    /// <summary>Bindable property for <see cref="PageRequestCommand"/>.</summary>
    public static readonly BindableProperty PageRequestCommandProperty = BindableProperty.Create(
        nameof(PageRequestCommand),
        typeof(ICommand),
        typeof(DataPager),
        propertyChanged: static (bindable, _, _) => ((DataPager)bindable).ApplyState());

    /// <summary>Bindable property for <see cref="SortKey"/>.</summary>
    public static readonly BindableProperty SortKeyProperty = BindableProperty.Create(
        nameof(SortKey),
        typeof(string),
        typeof(DataPager));

    /// <summary>Bindable property for <see cref="SortDescending"/>.</summary>
    public static readonly BindableProperty SortDescendingProperty = BindableProperty.Create(
        nameof(SortDescending),
        typeof(bool),
        typeof(DataPager));

    /// <summary>Bindable property for <see cref="QueryState"/>.</summary>
    public static readonly BindableProperty QueryStateProperty = BindableProperty.Create(
        nameof(QueryState),
        typeof(SearchQueryState),
        typeof(DataPager));

    /// <summary>Provides horizontal padding for pager buttons.</summary>
    private const double ButtonHorizontalPadding = 10;

    /// <summary>Provides vertical padding for pager buttons.</summary>
    private const double ButtonVerticalPadding = 6;

    /// <summary>Provides the minimum width for pager buttons.</summary>
    private const double ButtonMinimumWidth = 72;

    /// <summary>Provides vertical padding for the composed pager surface.</summary>
    private const double RootVerticalPadding = 4;

    /// <summary>Provides spacing for the composed pager surface.</summary>
    private const double LayoutSpacing = 6;

    /// <summary>Displays the current item range.</summary>
    private readonly Label _summaryLabel = CreateLabel("No items", isEmphasized: true);

    /// <summary>Displays the current page number and total pages.</summary>
    private readonly Label _statusLabel = CreateLabel("Page 1 of 1", isEmphasized: false);

    /// <summary>Requests the first page.</summary>
    private readonly Button _firstButton = CreateButton("First");

    /// <summary>Requests the previous page.</summary>
    private readonly Button _previousButton = CreateButton("Previous");

    /// <summary>Requests the next page.</summary>
    private readonly Button _nextButton = CreateButton("Next");

    /// <summary>Requests the last page.</summary>
    private readonly Button _lastButton = CreateButton("Last");

    /// <summary>The command behind <see cref="FirstPageCommand"/>.</summary>
    private readonly StateCommand _firstCommand;

    /// <summary>The command behind <see cref="PreviousPageCommand"/>.</summary>
    private readonly StateCommand _previousCommand;

    /// <summary>The command behind <see cref="NextPageCommand"/>.</summary>
    private readonly StateCommand _nextCommand;

    /// <summary>The command behind <see cref="LastPageCommand"/>.</summary>
    private readonly StateCommand _lastCommand;

    /// <summary>Initializes a new instance of the <see cref="DataPager"/> class.</summary>
    public DataPager()
    {
        var commands = PagingRules.CreateCommands(() => PaginationState, MoveToPage);
        _firstCommand = commands.First;
        _previousCommand = commands.Previous;
        _nextCommand = commands.Next;
        _lastCommand = commands.Last;
        _firstButton.Command = FirstPageCommand;
        _previousButton.Command = PreviousPageCommand;
        _nextButton.Command = NextPageCommand;
        _lastButton.Command = LastPageCommand;
        Content = CreateLayout();
        ApplyState();
    }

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
    public ICommand FirstPageCommand => _firstCommand;

    /// <summary>Gets the command that requests the previous page.</summary>
    public ICommand PreviousPageCommand => _previousCommand;

    /// <summary>Gets the command that requests the next page.</summary>
    public ICommand NextPageCommand => _nextCommand;

    /// <summary>Gets the command that requests the last page.</summary>
    public ICommand LastPageCommand => _lastCommand;

    /// <summary>Creates a page request for the specified zero-based page index.</summary>
    /// <param name="pageIndex">The requested page index.</param>
    /// <returns>The page request snapshot.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PageRequest CreateRequest(int pageIndex) =>
        PagingRules.CreateRequest(PaginationState, pageIndex, SortKey, SortDescending, QueryState);

    /// <summary>Emits a page request for the specified zero-based page index.</summary>
    /// <param name="pageIndex">The requested page index.</param>
    public void MoveToPage(int pageIndex)
    {
        var request = CreateRequest(pageIndex);
        CurrentRequest = request;

        _ = CommandExecution.TryExecute(PageRequestCommand, request);

        ApplyState();
    }

    /// <summary>Limits a page index to the pages that exist.</summary>
    /// <param name="pageIndex">The requested page index.</param>
    /// <param name="state">The pagination state, or <see langword="null"/> when the page count is unknown.</param>
    /// <returns>A page index from zero to the last page.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int ClampPageIndex(int pageIndex, PaginationState? state) =>
        PagingRules.ClampPageIndex(pageIndex, state);

    /// <summary>Builds the text that states the current page.</summary>
    /// <param name="state">The pagination state, or <see langword="null"/>.</param>
    /// <returns>The page number and page count.</returns>
    internal static string PageStatusText(PaginationState? state) =>
        state is null ? "Page 1 of 1" : string.Create(System.Globalization.CultureInfo.InvariantCulture, $"Page {state.PageNumber} of {state.TotalPages}");

    /// <summary>Creates a pager navigation button.</summary>
    /// <param name="text">The button text.</param>
    /// <returns>The configured button.</returns>
    private static Button CreateButton(string text)
    {
        var button = new Button { Text = text, Padding = new(ButtonHorizontalPadding, ButtonVerticalPadding), MinimumWidthRequest = ButtonMinimumWidth };
        button.SetDynamicResource(Button.BackgroundColorProperty, "CrissCrossAccentColor");
        button.SetDynamicResource(Button.TextColorProperty, "CrissCrossAccentTextColor");
        button.Margin = new(0, 0, LayoutSpacing, LayoutSpacing);
        return button;
    }

    /// <summary>Creates a pager display label.</summary>
    /// <param name="text">The label text.</param>
    /// <param name="isEmphasized">A value indicating whether the label should use bold text.</param>
    /// <returns>The configured label.</returns>
    private static Label CreateLabel(string text, bool isEmphasized)
    {
        var label = new Label { Text = text, FontAttributes = isEmphasized ? FontAttributes.Bold : FontAttributes.None };
        label.SetDynamicResource(Label.TextColorProperty, "CrissCrossTextColor");
        return label;
    }

    /// <summary>Creates the native MAUI pager layout.</summary>
    /// <returns>The composed pager view.</returns>
    private VerticalStackLayout CreateLayout()
    {
        var root = new VerticalStackLayout { Spacing = LayoutSpacing, Padding = new(0, RootVerticalPadding) };
        var buttonRow = new FlexLayout { Direction = FlexDirection.Row, Wrap = FlexWrap.Wrap, AlignItems = FlexAlignItems.Center };
        buttonRow.Children.Add(_firstButton);
        buttonRow.Children.Add(_previousButton);
        buttonRow.Children.Add(_nextButton);
        buttonRow.Children.Add(_lastButton);
        root.Children.Add(_summaryLabel);
        root.Children.Add(_statusLabel);
        root.Children.Add(buttonRow);
        return root;
    }

    /// <summary>Applies the current pagination state to labels, buttons, and command availability.</summary>
    private void ApplyState()
    {
        var state = PaginationState;
        _summaryLabel.Text = state?.SummaryText ?? "No items";
        _statusLabel.Text = PageStatusText(state);
        _firstButton.IsEnabled = FirstPageCommand.CanExecute(null);
        _previousButton.IsEnabled = PreviousPageCommand.CanExecute(null);
        _nextButton.IsEnabled = NextPageCommand.CanExecute(null);
        _lastButton.IsEnabled = LastPageCommand.CanExecute(null);

        StateCommand.RaiseAll(_firstCommand, _previousCommand, _nextCommand, _lastCommand);
    }
}
