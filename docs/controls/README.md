# Controls overview

CrissCross has themed controls for four UI frameworks:

| Package | Guide |
| --- | --- |
| `CrissCross.WPF.UI` | [WPF controls](wpf.md) |
| `CrissCross.WinUI.UI` | [WinUI controls](winui.md) |
| `CrissCross.Avalonia.UI` | [Avalonia controls](avalonia.md) |
| `CrissCross.Maui.UI` | [MAUI controls](maui.md) |

WPF, WinUI and Avalonia have nearly the same set: an app shell, inputs, lists, dialogs and notifications.
MAUI has the feature controls below, built from native MAUI views.
All four follow the [light, dark and high contrast themes](themes.md).

## Feature controls

A feature control does a whole job, such as paging or filtering.
It binds to a [shared state model](../state-models/README.md), so one view model can drive it on every framework.

| Control | What it does | Binds to |
| --- | --- | --- |
| `BusyOverlay` | Covers content while work runs. | `BusyOperation` |
| `CommandButton` | Runs a command and shows its progress and errors. | `CommandButtonState` |
| `SearchBox` | Takes search text and submits it. | `SearchQueryState` |
| `FilterBar` | Shows the filters in use, and removes them. | `SearchQueryState` |
| `DataFilterPanel` | Builds filters for a list. | `DataFilterPanelState` |
| `DataPager` | Moves between pages of results. | `PaginationState`, `PageRequest` |
| `DateTimeRangePicker` | Picks a start and end, or a preset range. | `DateTimeRange` |
| `Chip`, `ChipGroup` | Shows small choices that can be picked or removed. | `ChipModel`, `ChipGroupState` |
| `SegmentedControl` | Picks one of a few choices. | `SegmentedSelectionState` |
| `Stepper` | Leads the user through steps. | `StepperState` |
| `ReactiveFormField` | Wraps an input with its label, hint and errors. | `FormFieldState` |
| `ValidationSummary` | Lists what is wrong with a form. | `ValidationSummaryState` |
| `PropertyGridLite` | Edits a list of named values. | `PropertyGridState` |
| `ProcessValueIndicator` | Shows a reading with its range and alarm state. | `ProcessValueState` |
| `ThemeSwitcher` | Lets the user pick a theme. | `ThemePreferenceState` |
| `EmptyState` | Fills the space when there is nothing to show. | `EmptyStateModel` |

Some bindable property names differ on MAUI, for example `SearchState` where the other packages have `QueryState`.
Each guide lists the names for its framework.

## Limits

Controls that load pictures, documents or downloads limit their size.
[Control limits](../limits/README.md#control-limits) lists the defaults and how to change them.
