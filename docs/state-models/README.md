# Shared state models

State models describe what a control shows, without naming a UI framework. Put them in shared view models, and bind WPF, Avalonia or MAUI controls to them.

## Pick a model

Most state models are immutable snapshots. When a value changes, assign a new state instance to your view-model property and raise property change notification instead of mutating nested properties.

| Feature | Types |
| --- | --- |
| Busy and command state | `BusyOperation`, `CommandButtonState`, `CommandButtonStatus` |
| Search and paging | `SearchQueryState`, `PaginationState`, `PageRequest` |
| Filtering | `DataFilterPanelState`, `FilterDescriptor`, `FilterExpression`, `FilterToken`, `FilterOperator`, `FilterEditorKind` |
| Chips and segmented selection | `ChipModel`, `ChipModelOptions`, `ChipGroupState`, `ChipGroupSelectionMode`, `SegmentItem`, `SegmentedSelectionState` |
| Workflow steps | `StepDescriptor`, `StepDescriptorOptions`, `StepperState`, `StepStatus`, `StepperOrientation` |
| Validation and forms | `ValidationMessage`, `ValidationSummaryState`, `ValidationSeverity`, `FormFieldState` |
| Property editing | `PropertyDescriptorModel`, `PropertyDescriptorOptions`, `PropertyDescriptorGroup`, `PropertyGridState`, `PropertyEditorKind` |
| Date and time ranges | `DateTimeRange`, `DateTimeRangePreset`, `DateTimeRangePresetDefinition` |
| Theme preference | `ThemeChoice`, `ThemePreferenceState` |
| Empty states | `EmptyStateModel`, `EmptyStateVariant` |

## Find an item by its key

Chips, segments, steps and property descriptors implement `IKeyedItem`. `KeyedItems.Find` returns the first item with a key, or null, and `KeyedItems.IndexOf` returns its position. Both work on your own `IKeyedItem` types too.

## Filtering model

`FilterOperator` values:

```text
Equals
NotEquals
Contains
StartsWith
EndsWith
GreaterThan
GreaterThanOrEqual
LessThan
LessThanOrEqual
Between
```

`FilterEditorKind` values:

```text
Text
Number
Boolean
Enum
Date
DateTime
DateRange
Custom
```

Example:

```csharp
var descriptors = new[]
{
    new FilterDescriptor(
        key: "area",
        displayName: "Area",
        editorKind: FilterEditorKind.Enum,
        choices: new object?[] { "North", "South" })
};

var expressions = new[]
{
    new FilterExpression("area", FilterOperator.Equals, "North")
};

var state = new DataFilterPanelState(descriptors, expressions);
var query = state.ToSearchQueryState(text: "pump alarm", resultCount: 7);
```

## Property editing model

`PropertyEditorKind` values:

```text
Text
Number
Boolean
Enum
Color
Date
DateTime
Command
Custom
```

Example:

```csharp
var descriptors = new[]
{
    new PropertyDescriptorModel(
        key: "name",
        displayName: "Name",
        category: "Machine",
        editorKind: PropertyEditorKind.Text,
        value: "Pump 12",
        originalValue: "Pump 12"),
    new PropertyDescriptorModel(
        key: "enabled",
        displayName: "Enabled",
        category: "Machine",
        editorKind: PropertyEditorKind.Boolean,
        value: true,
        originalValue: true)
};

var inspector = new PropertyGridState(descriptors);
```

## Share one view model

Expose the models as public properties, and bind the controls of each UI framework to them.

```csharp
public sealed class OrdersViewModel : RxObject
{
    private SearchQueryState search = new();
    private PaginationState paging = new(pageIndex: 0, pageSize: 25, totalItemCount: 0);

    public SearchQueryState Search
    {
        get => search;
        private set => this.RaiseAndSetIfChanged(ref search, value);
    }

    public PaginationState Paging
    {
        get => paging;
        private set => this.RaiseAndSetIfChanged(ref paging, value);
    }

    public DataFilterPanelState Filters { get; } = new();
    public ValidationSummaryState Validation { get; } = new(Array.Empty<ValidationMessage>());

    public ReactiveCommand<PageRequest, RxVoid> PageRequested { get; }

    public OrdersViewModel()
    {
        PageRequested = ReactiveCommand.Create<PageRequest>(request =>
        {
            Paging = new PaginationState(request.PageIndex, request.PageSize, Paging.TotalItemCount);
        });

    }
}
```

WPF/Avalonia binding shape:

```xml
<ui:SearchBox QueryState="{Binding Search}" />
<ui:DataFilterPanel FilterState="{Binding Filters}" />
<ui:DataPager PaginationState="{Binding Paging}" PageRequestCommand="{Binding PageRequested}" />
<ui:ValidationSummary SummaryState="{Binding Validation}" />
```

MAUI binding shape:

```xml
<ui:SearchBox SearchState="{Binding Search}" />
<ui:DataFilterPanel FilterPanelState="{Binding Filters}" />
<ui:DataPager PaginationState="{Binding Paging}" PageRequestCommand="{Binding PageRequested}" />
<ui:ValidationSummary SummaryState="{Binding Validation}" />
```

The MAUI `DataFilterPanel` and `DateTimeRangePicker` stop listening to your commands while they are unloaded and listen again when they are loaded. A long-lived command therefore does not collect handlers from controls you have removed.

## Bind search, filters, and paging

```csharp
public sealed class SearchPageViewModel : RxObject
{
    private SearchQueryState search = new();
    private PaginationState paging = new(pageIndex: 0, pageSize: 20, totalItemCount: 0);

    public SearchQueryState Search
    {
        get => search;
        private set => this.RaiseAndSetIfChanged(ref search, value);
    }

    public DataFilterPanelState FilterPanel { get; } = new();

    public PaginationState Paging
    {
        get => paging;
        private set => this.RaiseAndSetIfChanged(ref paging, value);
    }

    public ReactiveCommand<string, RxVoid> SearchCommand { get; }
    public ReactiveCommand<PageRequest, RxVoid> PageCommand { get; }

    public SearchPageViewModel()
    {
        SearchCommand = ReactiveCommand.Create<string>(query =>
        {
            Search = new SearchQueryState(query, submittedText: query);
        });

        PageCommand = ReactiveCommand.Create<PageRequest>(request =>
        {
            Paging = new PaginationState(request.PageIndex, request.PageSize, Paging.TotalItemCount);
        });

    }
}
```

## Show busy work

```csharp
public sealed class ImportViewModel : RxObject
{
    private BusyOperation? importBusy;

    public BusyOperation? ImportBusy
    {
        get => importBusy;
        private set => this.RaiseAndSetIfChanged(ref importBusy, value);
    }

    public ReactiveCommand<RxVoid, RxVoid> ImportCommand { get; }

    public ImportViewModel()
    {
        ImportCommand = ReactiveCommand.CreateFromTask(async () =>
        {
            ImportBusy = new BusyOperation("Importing records");

            try
            {
                await Task.Delay(1000);
            }
            finally
            {
                ImportBusy = null;
            }
        });

    }
}
```

## Validate a form

```csharp
var summary = new ValidationSummaryState(new[]
{
    new ValidationMessage(
        fieldKey: "email",
        fieldDisplayName: "Email",
        message: "Email address is required.",
        severity: ValidationSeverity.Error)
});
```

## Use PropertyGridLite

```csharp
var descriptors = new[]
{
    new PropertyDescriptorModel(
        key: "host",
        displayName: "Host",
        category: "Connection",
        editorKind: PropertyEditorKind.Text,
        value: "localhost",
        originalValue: "localhost"),
    new PropertyDescriptorModel(
        key: "port",
        displayName: "Port",
        category: "Connection",
        editorKind: PropertyEditorKind.Number,
        value: 5432,
        originalValue: 5432)
};

var state = new PropertyGridState(descriptors);
```

WPF/Avalonia:

```xml
<ui:PropertyGridLite InspectorState="{Binding Inspector}" />
```

MAUI:

```xml
<ui:PropertyGridLite PropertyGridState="{Binding Inspector}" />
```
