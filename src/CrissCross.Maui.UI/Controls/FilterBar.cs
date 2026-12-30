// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;
using Microsoft.Maui.Layouts;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>Shows the active search filters, with commands to clear all of them or remove one. A filter token describes one active filter.</summary>
[System.Diagnostics.DebuggerDisplay("FilterBar: {SearchState}")]
public class FilterBar : ContentView
{
    /// <summary>Bindable property for <see cref="SearchState"/>.</summary>
    public static readonly BindableProperty SearchStateProperty = BindableProperty.Create(
        nameof(SearchState),
        typeof(SearchQueryState),
        typeof(FilterBar),
        propertyChanged: static (bindable, _, newValue) => ((FilterBar)bindable).ApplyState((SearchQueryState?)newValue));

    /// <summary>Bindable property for <see cref="ClearFiltersCommand"/>.</summary>
    public static readonly BindableProperty ClearFiltersCommandProperty = BindableProperty.Create(
        nameof(ClearFiltersCommand),
        typeof(ICommand),
        typeof(FilterBar),
        propertyChanged: static (bindable, _, _) => ((FilterBar)bindable).ApplyState(((FilterBar)bindable).SearchState));

    /// <summary>Bindable property for <see cref="RemoveFilterCommand"/>.</summary>
    public static readonly BindableProperty RemoveFilterCommandProperty = BindableProperty.Create(
        nameof(RemoveFilterCommand),
        typeof(ICommand),
        typeof(FilterBar),
        propertyChanged: static (bindable, _, _) => ((FilterBar)bindable).ApplyState(((FilterBar)bindable).SearchState));

    /// <summary>The resource key for the text color.</summary>
    private const string TextColorResourceKey = "CrissCrossTextColor";

    /// <summary>The resource key for the pale background color of a filter chip.</summary>
    private const string SubtleSurfaceColorResourceKey = "CrissCrossSubtleSurfaceColor";

    /// <summary>The smallest width of an action button.</summary>
    private const double ActionMinimumWidth = 96D;

    /// <summary>The space between the main parts of the bar.</summary>
    private const double RootSpacing = 8D;

    /// <summary>The space between items in a filter chip.</summary>
    private const double ChipSpacing = 6D;

    /// <summary>The left and right padding of a filter chip.</summary>
    private const double ChipPaddingHorizontal = 10D;

    /// <summary>The top and bottom padding of a filter chip.</summary>
    private const double ChipPaddingVertical = 4D;

    /// <summary>The label that summarizes the active filters.</summary>
    private readonly Label _summaryLabel = CreateLabel("No active filters", FontAttributes.Bold);

    /// <summary>The wrapping layout that holds the filter chips.</summary>
    private readonly FlexLayout _chipHost = new() { Direction = FlexDirection.Row, Wrap = FlexWrap.Wrap, AlignItems = FlexAlignItems.Center };

    /// <summary>The button that clears all active filters.</summary>
    private readonly Button _clearButton = ActionViews.CreateButton("Clear filters", ActionMinimumWidth);

    /// <summary>Initializes a new instance of the <see cref="FilterBar"/> class.</summary>
    public FilterBar()
    {
        Content = ActionViews.CreateRoot(RootSpacing, _summaryLabel, _chipHost, _clearButton);
        ApplyState(null);
    }

    /// <summary>Gets or sets the search state whose active filters are shown, or <see langword="null"/> for none.</summary>
    public SearchQueryState? SearchState
    {
        get => (SearchQueryState?)GetValue(SearchStateProperty);
        set => SetValue(SearchStateProperty, value);
    }

    /// <summary>Gets or sets the command run by the clear button. It receives the search state.</summary>
    public ICommand? ClearFiltersCommand
    {
        get => (ICommand?)GetValue(ClearFiltersCommandProperty);
        set => SetValue(ClearFiltersCommandProperty, value);
    }

    /// <summary>Gets or sets the command run when the user removes a removable filter. It receives the filter token.</summary>
    public ICommand? RemoveFilterCommand
    {
        get => (ICommand?)GetValue(RemoveFilterCommandProperty);
        set => SetValue(RemoveFilterCommandProperty, value);
    }

    /// <summary>Runs <see cref="ClearFiltersCommand"/> with the search state.</summary>
    /// <returns><c>true</c> when the command ran; <c>false</c> when there is no command or it cannot run.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public bool ClearFilters() =>CommandExecution.TryExecute(ClearFiltersCommand, SearchState);

    /// <summary>Runs <see cref="RemoveFilterCommand"/> for a filter token.</summary>
    /// <param name="token">The filter token to remove. It must not be null.</param>
    /// <returns><c>true</c> when the command ran; <c>false</c> when the token cannot be removed, or no command can run.</returns>
    /// <exception cref="ArgumentNullException">The token is <see langword="null"/>.</exception>
    public bool RemoveFilter(FilterToken token)
    {
        ArgumentExceptionHelper.ThrowIfNull(token);
        return token.IsRemovable && CommandExecution.TryExecute(RemoveFilterCommand, token);
    }

    /// <summary>Builds the text that states the number of active filters and any result summary.</summary>
    /// <param name="filterCount">The number of active filters.</param>
    /// <param name="resultSummary">The text about the results, or null or empty to leave it out.</param>
    /// <returns>The summary text.</returns>
    internal static string GetSummaryText(int filterCount, string? resultSummary)
    {
        if (filterCount == 0)
        {
            return "No active filters";
        }

        var filters = filterCount == 1
            ? "1 active filter"
            : string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{filterCount} active filters");
        return resultSummary is { Length: > 0 } ? $"{filters}, {resultSummary}" : filters;
    }

    /// <summary>Creates a label that uses the theme text color.</summary>
    /// <param name="text">The label text.</param>
    /// <param name="fontAttributes">The font attributes.</param>
    /// <returns>The configured label.</returns>
    private static Label CreateLabel(string text, FontAttributes fontAttributes)
    {
        var label = new Label { Text = text, FontAttributes = fontAttributes, VerticalTextAlignment = TextAlignment.Center };
        label.SetDynamicResource(Label.TextColorProperty, TextColorResourceKey);
        return label;
    }

    /// <summary>Creates an empty chip with a text label and a remove button.</summary>
    /// <returns>The chip view.</returns>
    private static HorizontalStackLayout CreateChip()
    {
        var chip = new HorizontalStackLayout { Spacing = ChipSpacing, Padding = new(ChipPaddingHorizontal, ChipPaddingVertical) };
        chip.SetDynamicResource(VisualElement.BackgroundColorProperty, SubtleSurfaceColorResourceKey);
        chip.Children.Add(CreateLabel(string.Empty, FontAttributes.None));
        chip.Children.Add(ActionViews.CreateButton("Remove", ActionMinimumWidth));
        return chip;
    }

    /// <summary>Updates the summary, chips, clear button and accessibility description for a state.</summary>
    /// <param name="state">The search state, or <see langword="null"/>.</param>
    private void ApplyState(SearchQueryState? state)
    {
        var filters = state?.ActiveFilters ?? [];
        _summaryLabel.Text = GetSummaryText(filters.Count, state?.ResultSummary);
        _clearButton.Command = ClearFiltersCommand;
        _clearButton.CommandParameter = state;
        _clearButton.IsEnabled = filters.Count > 0 && ClearFiltersCommand?.CanExecute(state) == true;

        while (_chipHost.Children.Count > filters.Count)
        {
            _chipHost.Children.RemoveAt(_chipHost.Children.Count - 1);
        }

        // The chips are kept, so a new state only changes what they show.
        for (var index = 0; index < filters.Count; index++)
        {
            if (index == _chipHost.Children.Count)
            {
                _chipHost.Children.Add(CreateChip());
            }

            UpdateChip((HorizontalStackLayout)_chipHost.Children[index], filters[index]);
        }

        SemanticProperties.SetDescription(this, _summaryLabel.Text);
    }

    /// <summary>Shows a filter token in a chip.</summary>
    /// <param name="chip">The chip view.</param>
    /// <param name="token">The filter token to show.</param>
    private void UpdateChip(HorizontalStackLayout chip, FilterToken token)
    {
        ((Label)chip.Children[0]).Text = token.DisplayText;
        var removeButton = (Button)chip.Children[1];
        removeButton.Command = RemoveFilterCommand;
        removeButton.CommandParameter = token;
        removeButton.IsEnabled = token.IsRemovable && RemoveFilterCommand?.CanExecute(token) == true;
        SemanticProperties.SetDescription(chip, token.DisplayText);
    }
}
