# Navigation

CrissCross moves between screens by view model. A view model asks for another view model, and the navigation host finds the view, shows it, and keeps the history.

## Navigate from a view model

Implement `IUseHostedNavigation`, then ask for the view model you want:

```csharp
public sealed class ShellViewModel : RxObject, IUseHostedNavigation
{
    public ShellViewModel() =>
        OpenSettings = ReactiveCommand.Create(() =>
            this.NavigateToView(new NavigationKeyRequest<SettingsViewModel>()));

    public ReactiveCommand<RxVoid, RxVoid> OpenSettings { get; }
}
```

| Method | Use |
| --- | --- |
| `NavigateToView<TViewModel>(NavigationKeyRequest<TViewModel>)` | Go to a view model. The request can carry a contract, a parameter and a cancellation token. |
| `NavigateToView(Type, NavigationRequestOptions)` | Go to a view model type picked at run time. |
| `NavigateTo<TNavigationKey>(NavigationKeyRequest<TNavigationKey>)` | Go to a view model or view registered under an interface or base class. |
| `NavigateToViewAndClearHistory<TViewModel>(NavigationKeyRequest<TViewModel>)` | Go to a view model and clear the history. |
| `NavigateBack([hostName], [parameter])` | Go back, on a named host if you give one. |
| `CanNavigateBack([hostName])` | An `IObservable<bool>` that says whether there is anything to go back to. |
| `ClearHistory([hostName])` | Clear the history. |
| `WhenSetup([hostName])` | An `IObservable<bool>` that says when the host is ready. |
| `SetMainNavigationHost(...)` | Make a host the main one. |
| `WhenNavigating(...)`, `WhenNavigatedTo(...)`, `WhenNavigatedFrom(...)` | Run code when navigation starts, arrives or leaves. `WhenNavigating` can cancel it. |

## History limit

A host keeps its newest 100 history entries, with the one on screen, and releases older views.
Going all the way back ends on the oldest entry kept.

```csharp
// Every host that has no limit of its own.
RoutedNavigationEngine.DefaultMaximumHistoryDepth = 500;

// One host. Null, the default, follows the line above. Zero or less keeps every entry.
NavigationFrame.MaximumHistoryDepth = 20;
```

- A limit of 1 acts as 2, so that there is an entry to go back to.
- A new limit applies from the next navigation.
- The MAUI `NavigationShell` also takes the dropped pages off the Shell's page stack.
- The WinForms host does not dispose a view it drops, because your app may use it again.
- A custom navigation surface can implement `IRoutedNavigationHistorySurface` to be told which views were dropped.

## Handlers and view lifetime

Navigation handlers belong to their view and do not keep it in memory.
When nothing else holds the view, it is collected with its handlers.

- Keep a reference to an object that listens but is not shown or registered anywhere.
- Dispose the view's `CleanUp` to remove its handlers at once.

## Types

| Feature | Types | Use |
| --- | --- | --- |
| Reactive base object | `RxObject`, `IRxObject`, `RxObjectMixins` | Base class and helpers for ReactiveUI view models with navigation lifecycle flags. |
| Your own view model base | `RxObjectState`, `RxObjectOperations` | What `RxObject` keeps and does, for a class that implements `IRxObject` itself. |
| Building a navigation host | `HostViewResolver`, `NavigationHostNaming`, `NavigationHostNameState` | View lookup and host naming, as the built-in hosts do them. |
| Page transitions | `INavigationAnimationPreference` | A MAUI or WinUI view says whether it is animated into view. |
| View-model routed hosts | `IViewModelRoutedViewHost`, `ViewModelRoutedViewHostMixins` | Platform-neutral navigation contract used by WPF, Avalonia, MAUI, and WinForms hosts. |
| Navigation lifecycle | `IAmBuilt`, `ISetNavigation`, `INotifiyNavigation`, `IUseNavigation`, `IUseHostedNavigation`, `INotifiyRoutableViewModel` | Optional interfaces for setup, hosted navigation, and navigation notifications. |
| Build-completion signal | `EventSignal`, `RxObjectMixins.BuildComplete`, `BuildCompleteDisposable`, `SetupComplete` | Defers work until application dependency registration has completed. |
| Navigation events | `IViewModelNavigationBaseEventArgs`, `IViewModelNavigationEventArgs`, `IViewModelNavigatingEventArgs`, `ViewModelNavigationBaseEventArgs`, `ViewModelNavigationEventArgs`, `ViewModelNavigatingEventArgs` | Event argument models for navigating, navigated, and lifecycle notifications. |
| Navigation requests | `NavigationRequestOptions`, `NavigationKeyRequest<TKey>`, `ViewModelNavigationRequest<TViewModel,TView>`, `ViewNavigationRequest<TViewModel,TView>` | Carries typed/runtime lookup keys, contracts, parameters, supplied instances, and cancellation. |
| Navigation registration | `INavigationRegistry`, `NavigationRegistry`, `NavigationRegistration<TViewModelKey,TViewModel,TViewKey,TView>`, `NavigationRegistryExtensions` | Registers concrete or interface/base-keyed ViewModel/View factory pairs. |
| Bidirectional navigation | `IBidirectionalNavigator`, `NavigationExtensions`, `NavigationResolution`, `NavigationResolution<TViewModel,TView>`, `NavigationJournal` | Resolves views from view models and view models from views, then maintains journal history. |
| Resolved routed hosts | `IResolvedViewModelRoutedViewHost` | Adds registry-based navigation-key resolution to a platform routed host. |
| Navigation exceptions | `NavigationRegistrationException`, `NavigationResolutionException` | Explicit errors for duplicate, missing, or invalid navigation registrations. |
| Navigation metadata | `NavigationType`, `NavigationSourceKind` | Describes normal, reset, and back navigation plus origin source. |

## RxObject

Use `RxObject` for view models that need ReactiveUI notifications, setup completion, and navigation lifecycle support.

```csharp
using CrissCross;

public sealed class DashboardViewModel : RxObject
{
    private string title = "Dashboard";

    public string Title
    {
        get => title;
        set => this.RaiseAndSetIfChanged(ref title, value);
    }

    public DashboardViewModel()
    {
        this.BuildComplete(() => Title = "Dashboard ready");
    }
}
```

### A view model with its own base class

`RxObject` is optional. A class that has to derive from another `ReactiveObject` type implements `IRxObject`, keeps an `RxObjectState`, and forwards each member to `RxObjectOperations`:

```csharp
using CrissCross;
using ReactiveUI;
using ReactiveUI.Primitives.Disposables;

public sealed class DeviceViewModel : ReactiveObject, IRxObject
{
    private RxObjectState state = RxObjectOperations.CreateState();

    public string? Name => RxObjectOperations.GetName(this);

    public string? DisplayName
    {
        get => state.DisplayName;
        set => RxObjectOperations.SetDisplayName(this, ref state, value);
    }

    public bool IsDisposed => RxObjectOperations.IsDisposed(in state);

    public void Dispose() => RxObjectOperations.Dispose(in state, true);

    public void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
    {
    }

    public void WhenNavigatedFrom(IViewModelNavigationEventArgs e)
    {
    }

    public void WhenNavigating(IViewModelNavigatingEventArgs e)
    {
    }
}
```

`state.Disposables` holds what the object disposes with itself. The `RxObjectMixins` helpers work on every `IRxObject`.

### Wait for setup

`BuildComplete(Action)` registers work that must wait until dependency registration is finished. `BuildCompleteDisposable(Action)` does the same and returns the subscription. After all registrations are present, call `AppLocator.CurrentMutable.SetupComplete()` once to publish the build-complete signal and run those callbacks.

## Navigation registry

Use `NavigationRegistry` when you need explicit view-model to view registrations or bidirectional resolution independent of a platform host.

```csharp
using CrissCross;
using Microsoft.Extensions.DependencyInjection;
using ReactiveUI.Primitives;

var services = new ServiceCollection();

services.AddSingleton<HomeViewModel>();
services.AddTransient<HomeView>();

var registry = new NavigationRegistry()
    .Register<HomeViewModel, HomeView>(
        sp => sp.GetRequiredService<HomeViewModel>(),
        sp => sp.GetRequiredService<HomeView>(),
        contract: "home");

services.AddSingleton<INavigationRegistry>(registry);
```

Resolve a request:

```csharp
var provider = services.BuildServiceProvider();
var registry = provider.GetRequiredService<INavigationRegistry>();

var resolution = await registry
    .CreateNavigator(provider)
    .NavigateViewModel(
        new ViewModelNavigationRequest<HomeViewModel, HomeView>
        {
            Options = new NavigationRequestOptions { Contract = "home" }
        })
    .FirstAsync();

var viewModel = resolution.ViewModel;
var view = resolution.View;
```
