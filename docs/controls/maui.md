# MAUI controls

`CrissCross.Maui.UI` has native MAUI controls that bind to the shared state models.

## Register MAUI UI

```csharp
builder
    .UseMauiApp<App>()
    .UseCrissCrossMauiUi();

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        Resources.UseCrissCrossMauiUiResources();
    }

    protected override Window CreateWindow(IActivationState? activationState) => new(new AppShell());
}
```

You can also merge the XAML resource dictionary manually:

```xml
<Application
    x:Class="Example.App"
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
    xmlns:styles="clr-namespace:CrissCross.Maui.UI.Resources.Styles;assembly=CrissCross.Maui.UI">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <styles:CrissCrossMauiUi />
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

## MAUI UI controls

Use this XAML namespace for MAUI UI controls:

```xml
xmlns:ui="clr-namespace:CrissCross.Maui.UI.Controls;assembly=CrissCross.Maui.UI"
```

| Control | Primary state | Important members |
| --- | --- | --- |
| `AlarmBanner` | alarm presentation | `IsActive`, `Message`, `Severity`, `AcknowledgeCommand`, `CloseCommand`. |
| `AsyncCommandButton` | command state | `Command`, `CancelCommand`, `CancelText`, async/cancel presentation. |
| `BusyOverlay` | `BusyOperation` | Busy content overlay and progress state. |
| `Card`, `CardAction`, `CardColor`, `CardExpander` | card presentation | Base card content, actions, title/subtitle/color, expandable header/content, and `IsExpanded`. |
| `Chip` | `ChipModel` | Text, selected state, close/remove behavior. |
| `ChipGroup` | `ChipGroupState` | Multiple chips with selection mode. |
| `CommandButton` | `CommandButtonState` | `State`, `IsExecuting`, `Progress`, command presentation. |
| `DataFilterPanel` | `DataFilterPanelState` | `FilterPanelState`, `ApplyFiltersCommand`. |
| `DataPager` | `PaginationState`, `PageRequest` | `PaginationState`, `CurrentRequest`, `PageRequestCommand`, page commands. |
| `DateTimeRangePicker` | `DateTimeRange` | `Range`, `ApplyRangeCommand`. |
| `EmptyState` | `EmptyStateModel` | Empty/loading/error/success placeholder. |
| `FilterBar` | `SearchQueryState` | `SearchState`, `ClearFiltersCommand`. |
| `InfoBadge`, `InfoBadgeSeverity` | status badge | Severity-driven compact status indicator. |
| `InfoBar`, `InfoBarSeverity` | message surface | `IsOpen` (hidden until you set it), `Title`, `Message`, `Severity`, `ActionText`, `ActionCommand`. |
| `PersonPicture` | identity presentation | `DisplayName`, `Initials`, `Source`. |
| `PropertyGridLite` | `PropertyGridState` | `PropertyGridState`, `UpdatePropertyCommand`. |
| `RatingControl` | rating value | `Value`, `MaxRating`, `IsReadOnly`, `ValueChangedCommand`. |
| `ReactiveFormField` | `FormFieldState` | `FieldState`. |
| `SearchBox` | `SearchQueryState` | `Text`, `SearchState`, `SubmitCommand`, `SubmitSearch()`. |
| `SegmentedControl` | `SegmentedSelectionState` | `State`, `SelectedKey`, `SelectionCommand`, `SelectSegment`. |
| `Snackbar` | transient message | `IsShown`, `Title`, `Message`, `IsCloseButtonEnabled`, `CloseCommand`. |
| `Stepper` | `StepperState` | `StepperState`, `StepCommand`. |
| `ThemeSwitcher` | `ThemePreferenceState` | `ThemeState`, `ChangeThemeCommand`. |
| `ValidationSummary` | `ValidationSummaryState` | `SummaryState`. |

## MAUI examples

Search box:

```xml
<ui:SearchBox
    Text="{Binding Search.Text}"
    SearchState="{Binding Search}"
    SubmitCommand="{Binding SubmitSearchCommand}" />
```

Data pager:

```xml
<ui:DataPager
    PaginationState="{Binding Paging}"
    PageRequestCommand="{Binding PageRequestCommand}" />
```

Stepper:

```xml
<ui:Stepper
    StepperState="{Binding WizardSteps}"
    StepCommand="{Binding StepCommand}" />
```

Theme switcher:

```xml
<ui:ThemeSwitcher
    ThemeState="{Binding ThemePreference}"
    ChangeThemeCommand="{Binding ChangeThemeCommand}" />
```
