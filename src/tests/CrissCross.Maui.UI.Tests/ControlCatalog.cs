// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.Maui.Controls;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Every public control with a parameterless constructor, with typed access to the properties it declares.</summary>
/// <remarks>A new control or property must be added here; nothing finds it automatically.</remarks>
internal static class ControlCatalog
{
    /// <summary>Gets one entry for each control.</summary>
    internal static IReadOnlyList<Entry> Entries { get; } =
    [
        Of(
            static () => new AlarmBanner(),
            static control => control.IsActive = Same(control.IsActive),
            static control => control.IsClosable = Same(control.IsClosable),
            static control => control.Message = Same(control.Message),
            static control => control.Severity = Same(control.Severity),
            static control => control.AcknowledgeText = Same(control.AcknowledgeText),
            static control => control.IsAcknowledgeVisible = Same(control.IsAcknowledgeVisible),
            static control => control.AcknowledgeCommand = Same(control.AcknowledgeCommand),
            static control => control.CloseCommand = Same(control.CloseCommand)),
        Of(
            static () => new AsyncCommandButton(),
            static control => control.CancelCommand = Same(control.CancelCommand),
            static control => control.CancelText = Same(control.CancelText),
            static control => control.State = Same(control.State),
            static control => control.IsExecuting = Same(control.IsExecuting),
            static control => control.Progress = Same(control.Progress),
            static control => control.ExecutingText = Same(control.ExecutingText),
            static control => control.ErrorText = Same(control.ErrorText)),
        Of(
            static () => new BusyOverlay(),
            static control => control.Operation = Same(control.Operation),
            static control => control.IsBusy = Same(control.IsBusy)),
        Of(
            static () => new Card()),
        Of(
            static () => new CardAction(),
            static control => control.IsChevronVisible = Same(control.IsChevronVisible)),
        Of(
            static () => new CardColor(),
            static control => control.Title = Same(control.Title),
            static control => control.Subtitle = Same(control.Subtitle),
            static control => control.Color = Same(control.Color)),
        Of(
            static () => new CardExpander(),
            static control => control.Header = Same(control.Header),
            static control => control.ExpandedContent = Same(control.ExpandedContent),
            static control => control.IsExpanded = Same(control.IsExpanded),
            static control => control.ContentPadding = Same(control.ContentPadding)),
        Of(
            static () => new Chip(),
            static control => control.Model = Same(control.Model),
            static control => control.IsSelected = Same(control.IsSelected),
            static control => control.RemoveCommand = Same(control.RemoveCommand)),
        Of(
            static () => new ChipGroup(),
            static control => control.State = Same(control.State),
            static control => control.SelectionMode = Same(control.SelectionMode),
            static control => control.SelectionCommand = Same(control.SelectionCommand),
            static control => control.RemoveCommand = Same(control.RemoveCommand)),
        Of(
            static () => new CommandButton(),
            static control => control.State = Same(control.State),
            static control => control.IsExecuting = Same(control.IsExecuting),
            static control => control.Progress = Same(control.Progress),
            static control => control.ExecutingText = Same(control.ExecutingText),
            static control => control.ErrorText = Same(control.ErrorText)),
        Of(
            static () => new DataFilterPanel(),
            static control => control.FilterPanelState = Same(control.FilterPanelState),
            static control => control.ApplyFiltersCommand = Same(control.ApplyFiltersCommand),
            static control => control.ClearFiltersCommand = Same(control.ClearFiltersCommand),
            static control => control.SearchText = Same(control.SearchText),
            static control => control.ResultCount = Same(control.ResultCount),
            static control => control.SubmittedQueryState = Same(control.SubmittedQueryState)),
        Of(
            static () => new DataPager(),
            static control => control.PaginationState = Same(control.PaginationState),
            static control => control.CurrentRequest = Same(control.CurrentRequest),
            static control => control.PageRequestCommand = Same(control.PageRequestCommand),
            static control => control.SortKey = Same(control.SortKey),
            static control => control.SortDescending = Same(control.SortDescending),
            static control => control.QueryState = Same(control.QueryState)),
        Of(
            static () => new DateTimeRangePicker(),
            static control => control.Range = Same(control.Range),
            static control => control.ApplyRangeCommand = Same(control.ApplyRangeCommand)),
        Of(
            static () => new EmptyState(),
            static control => control.Model = Same(control.Model),
            static control => control.PrimaryCommand = Same(control.PrimaryCommand)),
        Of(
            static () => new FilterBar(),
            static control => control.SearchState = Same(control.SearchState),
            static control => control.ClearFiltersCommand = Same(control.ClearFiltersCommand),
            static control => control.RemoveFilterCommand = Same(control.RemoveFilterCommand)),
        Of(
            static () => new InfoBadge(),
            static control => control.Severity = Same(control.Severity)),
        Of(
            static () => new InfoBar(),
            static control => control.Title = Same(control.Title),
            static control => control.Message = Same(control.Message),
            static control => control.Severity = Same(control.Severity),
            static control => control.ActionText = Same(control.ActionText),
            static control => control.ActionCommand = Same(control.ActionCommand)),
        Of(
            static () => new PersonPicture(),
            static control => control.DisplayName = Same(control.DisplayName),
            static control => control.Initials = Same(control.Initials),
            static control => control.Source = Same(control.Source)),
        Of(
            static () => new ProcessValueIndicator(),
            static control => control.State = Same(control.State),
            static control => control.NormalStatusColor = Same(control.NormalStatusColor),
            static control => control.AlarmStatusColor = Same(control.AlarmStatusColor),
            static control => control.BadQualityStatusColor = Same(control.BadQualityStatusColor),
            static control => control.InvalidConfigurationStatusColor = Same(control.InvalidConfigurationStatusColor),
            static control => control.RangeTrackColor = Same(control.RangeTrackColor)),
        Of(
            static () => new PropertyGridLite(),
            static control => control.PropertyGridState = Same(control.PropertyGridState),
            static control => control.UpdatePropertyCommand = Same(control.UpdatePropertyCommand),
            static control => control.CommitChangesCommand = Same(control.CommitChangesCommand),
            static control => control.SearchText = Same(control.SearchText)),
        Of(
            static () => new RatingControl(),
            static control => control.Value = Same(control.Value),
            static control => control.MaxRating = Same(control.MaxRating),
            static control => control.ValueChangedCommand = Same(control.ValueChangedCommand),
            static control => control.IsReadOnly = Same(control.IsReadOnly)),
        Of(
            static () => new ReactiveFormField(),
            static control => control.FieldState = Same(control.FieldState),
            static control => control.State = Same(control.State),
            static control => control.Header = Same(control.Header),
            static control => control.HelperText = Same(control.HelperText),
            static control => control.FieldKey = Same(control.FieldKey),
            static control => control.Messages = Same(control.Messages),
            static control => control.IsRequired = Same(control.IsRequired)),
        Of(
            static () => new SearchBox(),
            static control => control.SearchState = Same(control.SearchState),
            static control => control.SubmitCommand = Same(control.SubmitCommand)),
        Of(
            static () => new SegmentedControl(),
            static control => control.State = Same(control.State),
            static control => control.SelectedKey = Same(control.SelectedKey),
            static control => control.SelectionCommand = Same(control.SelectionCommand)),
        Of(
            static () => new Snackbar(),
            static control => control.IsShown = Same(control.IsShown),
            static control => control.IsCloseButtonEnabled = Same(control.IsCloseButtonEnabled),
            static control => control.Title = Same(control.Title),
            static control => control.Message = Same(control.Message),
            static control => control.CloseCommand = Same(control.CloseCommand)),
        Of(
            static () => new CrissCrossStepper(),
            static control => control.StepperState = Same(control.StepperState),
            static control => control.StepCommand = Same(control.StepCommand)),
        Of(
            static () => new ThemeSwitcher(),
            static control => control.ThemeState = Same(control.ThemeState),
            static control => control.ChangeThemeCommand = Same(control.ChangeThemeCommand)),
        Of(
            static () => new ValidationSummary(),
            static control => control.SummaryState = Same(control.SummaryState)),
    ];

    /// <summary>Creates a control of a type.</summary>
    /// <param name="type">The control type.</param>
    /// <returns>The new control.</returns>
    /// <exception cref="InvalidOperationException">The catalog has no control of that type.</exception>
    internal static BindableObject Create(Type type)
    {
        foreach (var entry in Entries)
        {
            if (entry.Type == type)
            {
                return entry.Create();
            }
        }

        throw new InvalidOperationException($"Add {type.Name} to the control catalog.");
    }

    /// <summary>Gives a value back, so that writing it to the property it came from is not a self assignment.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The same value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static T Same<T>(T value) => value;

    /// <summary>Describes one control.</summary>
    /// <typeparam name="TControl">The control type.</typeparam>
    /// <param name="create">Creates the control.</param>
    /// <param name="roundTrips">Each writes the value of one property back to it.</param>
    /// <returns>The entry.</returns>
    private static Entry Of<TControl>(Func<TControl> create, params Action<TControl>[] roundTrips)
        where TControl : BindableObject =>
        new(typeof(TControl), create, Array.ConvertAll(roundTrips, static trip => (Action<BindableObject>)(control => trip((TControl)control))));

    /// <summary>One control.</summary>
    /// <param name="Type">The control type.</param>
    /// <param name="Create">Creates the control.</param>
    /// <param name="RoundTrips">Each writes the value of one property back to it.</param>
    internal sealed record Entry(Type Type, Func<BindableObject> Create, Action<BindableObject>[] RoundTrips);
}
