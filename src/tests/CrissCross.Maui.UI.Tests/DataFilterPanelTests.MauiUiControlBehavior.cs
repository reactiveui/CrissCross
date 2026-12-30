// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Maui.UI.Tests.MauiUiControlBehaviorFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>DataFilterPanel</c>.</summary>
public sealed partial class DataFilterPanelTests
{
    /// <summary>Verifies each state-only MAUI control retains its projected state and command boundary.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task StateControls_ProjectSharedModelsAndCommands()
    {
        var command = new CaptureCommand();
        var filterState = new DataFilterPanelState();
        var range = new DateTimeRange(null, null);
        var emptyModel = new EmptyStateModel("Nothing here");
        var search = new SearchQueryState("filter");
        var propertyState = new PropertyGridState();
        var stepperState = new StepperState([]);
        var themeState = new ThemePreferenceState(ThemeChoice.Dark);
        var validationState = new ValidationSummaryState([]);

        var filterPanel = new DataFilterPanel { FilterPanelState = filterState, ApplyFiltersCommand = command };
        var picker = new DateTimeRangePicker { Range = range, ApplyRangeCommand = command };
        var empty = new EmptyState { Model = emptyModel, PrimaryCommand = command };
        var filterBar = new FilterBar { SearchState = search, ClearFiltersCommand = command };
        var grid = new PropertyGridLite { PropertyGridState = propertyState, UpdatePropertyCommand = command };
        var field = new ReactiveFormField { FieldState = FormFieldState.Warning };
        var stepper = new CrissCrossStepper { StepperState = stepperState, StepCommand = command };
        var theme = new ThemeSwitcher { ThemeState = themeState, ChangeThemeCommand = command };
        var validation = new ValidationSummary { SummaryState = validationState };
        var asyncButton = new AsyncCommandButton { CancelCommand = command, CancelText = "Stop" };

        await Assert.That(filterPanel.FilterPanelState).IsEqualTo(filterState);
        await Assert.That(picker.Range).IsEqualTo(range);
        await Assert.That(empty.Model).IsEqualTo(emptyModel);
        await Assert.That(filterBar.SearchState).IsEqualTo(search);
        await Assert.That(grid.PropertyGridState).IsEqualTo(propertyState);
        await Assert.That(field.FieldState).IsEqualTo(FormFieldState.Warning);
        await Assert.That(stepper.StepperState).IsEqualTo(stepperState);
        await Assert.That(theme.ThemeState).IsEqualTo(themeState);
        await Assert.That(validation.SummaryState).IsEqualTo(validationState);
        await Assert.That(asyncButton.CancelCommand).IsEqualTo(command);
        await Assert.That(asyncButton.CancelText).IsEqualTo("Stop");
    }
}
