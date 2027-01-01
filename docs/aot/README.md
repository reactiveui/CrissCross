# Trimming and Native AOT

Trimming removes code that your app does not appear to use. Native AOT compiles your app to machine code when you publish it, and always trims.
Both can remove code that is only reached through reflection, so CrissCross has a typed way to do each of those jobs.

## What each package supports

| Packages | Trimming and Native AOT | How it is checked |
| --- | --- | --- |
| `CrissCross`, `CrissCross.Plot.Core` | Yes, on .NET 10 and .NET 11 | Analyzers on every build, and apps published with Native AOT on Linux |
| `CrissCross.Avalonia`, `CrissCross.Avalonia.UI` | Yes, on .NET 10 and .NET 11 | Analyzers on every build, and apps published with Native AOT on Linux and Windows |
| `CrissCross.Maui`, `CrissCross.Maui.UI`, `CrissCross.Maui.Plot` | Yes, on .NET 10 and .NET 11 | Analyzers on every build. The charts are also published for Android with full trimming |
| `CrissCross.WinUI`, `CrissCross.WinUI.UI` | Yes, with the typed calls below | Analyzers on every build |
| WPF packages | No | WPF does not support trimming, and Native AOT needs trimming |
| `CrissCross.WinForms` | No | Windows Forms does not support trimming, and Native AOT needs trimming |

The `.Reactive` variants support the same as their sibling.

The typed calls work in every app, WPF and Windows Forms included. Shared view models can use them everywhere.

## Read the warnings

A CrissCross method that needs reflection gives a build warning when `PublishTrimmed` or `PublishAot` is set.
The warning names the method to use instead. An app with no warnings from CrissCross does not need reflection from it.

Publish and run the app before you release it. A normal debug run does not trim.

## Navigation

Register each view model with its view, and pass methods that create them:

```csharp
registry.Register<HomeViewModel, HomeView>(
    static _ => new HomeViewModel(),
    static _ => new HomeView());
```

Then navigate with a type argument or an instance:

| Instead of | Use |
| --- | --- |
| `NavigateToView(typeof(HomeViewModel))` | `NavigateToView(new NavigationKeyRequest<HomeViewModel>())` |
| A view model `Type` passed to a host | `host.Navigate(new HomeViewModel())` |

`NavigationView` creates pages from their type. In a trimmed app, give it an `IPageService` or a service provider that creates your pages.

## Observing properties

View models used in `WhenAnyValue` must be `public` or `internal`, not `private`.

`ToListOfObservables` takes a method that returns an observable for each item:

```csharp
items.ToListOfObservables(static item => item.WhenAnyValue(static x => x.Title));
```

## Saved settings

### Avalonia

Give `JsonFileStore` the JSON details of your own types. `System.Text.Json` generates them when you build:

```csharp
[JsonSerializable(typeof(WindowLayout))]
internal partial class SettingsJson : JsonSerializerContext;
```

```csharp
var store = new JsonFileStore("settings", SettingsJson.Default);
```

Or add one type at a time with `store.AllowType(SettingsJson.Default.WindowLayout)`.
Simple values and Avalonia's own sizes, points and thicknesses need nothing.
`SetData` throws `NotSupportedException` for any other type that has no JSON details. This includes enums, arrays and lists.

### WPF and WinUI

`[Trackable]` properties are saved without reflection, because their accessors are generated when you build.

A class that derives from a marked class saves what its base type marks, even when it marks nothing itself.
The generator does not cover every declaration, such as a generic class or a marked `override`.
For such a derived class, only what its closest covered base type marks is saved.

For a type that you cannot mark, name its properties and events with methods:

```csharp
tracker.Configure(new TrackingRequest<MainWindow>())
    .Property("Width", static w => w.Width, static (w, value) => w.Width = value, 640d)
    .PersistOn("Closed", static (w, save) =>
    {
        void OnClosed(object sender, WindowEventArgs e) => save();
        w.Closed += OnClosed;
        return Scope.Create(() => w.Closed -= OnClosed);
    });
```

`Scope` is in `ReactiveUI.Primitives.Disposables`.

WPF has only these forms. On WinUI, the calls that take a property expression, or only the name of an event, need reflection and give a warning.
For values of your own types, call `JsonFileStore.AllowType` with their `JsonTypeInfo`, as for Avalonia.

A `[TypeConverter]` on your type is not used when settings are restored.

## Charts and the plotting engine

- `Palette.GetPalettes()` and `Colormap.GetColormaps()` list the built-in types without reflection.
- Your own named color table implements `INamedColors`, or derives from `NamedColorsBase` and overrides `GetAllColors`.
- For number types other than the built-in ones, call `NumericConversion.AddValues`, `SubtractValues`, `MultiplyValues` and `IsLessThanOrEqual`. The `Create...Function` methods throw `InvalidOperationException` for any other type.

## Bindings in XAML

- **Avalonia:** use compiled bindings, with `x:DataType` on the view.
- **WinUI:** use `x:Bind` in your views. `{Binding}` needs reflection.
- **MAUI:** use compiled bindings, with `x:DataType` on the page.
