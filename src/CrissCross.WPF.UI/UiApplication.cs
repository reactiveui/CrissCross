// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Provides the main window and resources for a WPF application or a fallback when the application lacks the library's resources.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public class UiApplication
{
    /// <summary>The wrapper each thread has made.</summary>
    [ThreadStatic]
    private static UiApplicationCurrentState _current;

    /// <summary>Holds the WPF application if it has the library's resource dictionaries.</summary>
    private readonly Application? _application;

    /// <summary>The values that change while the instance is in use.</summary>
    private UiApplicationState _state;

    /// <summary>Initializes a new instance of the <see cref="UiApplication"/> class.</summary>
    /// <param name="application">The WPF application to use if its merged dictionaries include the library's resources.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public UiApplication(Application application) => _application = LibraryApplication(application, application?.Resources);

    /// <summary>Gets the UI application wrapper for the current thread.</summary>
    public static UiApplication Current
    {
        get
        {
            if (_current.Application is null)
            {
                var application = new UiApplication(Application.Current);
                _current = _current with { Application = application };
            }

            return _current.Application;
        }
    }

    /// <summary>Gets a value indicating whether this instance wraps a WPF application that has the library's resources.</summary>
    public bool IsApplication => _application is not null;

    /// <summary>Gets or sets the application's main window.</summary>
    /// <value>The application's main window, or the locally stored window if the application has none.</value>
    public Window? MainWindow
    {
        get => _application?.MainWindow ?? _state.MainWindow;
        set
        {
            _application?.MainWindow = value;

            _state = _state with { MainWindow = value };
        }
    }

    /// <summary>Gets the application's resources or a local dictionary with the library's theme and control resources.</summary>
    public ResourceDictionary Resources
    {
        get
        {
            var resources = _state.Resources;
            if (resources is null)
            {
                resources = [];
                _state = _state with { Resources = resources };

                TryFill(resources, FillWithLibraryResources);
            }

            return _application?.Resources ?? resources;
        }
    }

    /// <summary>Looks up a resource by key in the application or fallback resource dictionary.</summary>
    /// <param name="resourceKey">The resource key.</param>
    /// <returns>The resource associated with the key, or null if the key is not found.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object TryFindResource(object resourceKey) => Resources[resourceKey];

    /// <summary>Shuts down the wrapped WPF application, if one is available.</summary>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Shutdown() => _application?.Shutdown();

    /// <summary>Picks the application to wrap, which is one that has the library's resources.</summary>
    /// <param name="application">The application, or null when there is none.</param>
    /// <param name="resources">The resources of the application, or null when there is none.</param>
    /// <returns>The application, or null if it is not to be wrapped.</returns>
    internal static Application? LibraryApplication(Application? application, ResourceDictionary? resources) =>
        resources is not null && HasLibraryResources(resources) ? application : null;

    /// <summary>Fills a dictionary of resources, and reports rather than throws when that fails.</summary>
    /// <param name="resources">The dictionary.</param>
    /// <param name="fill">Adds the resources.</param>
    internal static void TryFill(ResourceDictionary resources, Action<ResourceDictionary> fill)
    {
        try
        {
            fill(resources);
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
        }
    }

    /// <summary>Applies the system accent and merges the theme and control resources of the library.</summary>
    /// <param name="resources">The dictionary to add to.</param>
    private static void FillWithLibraryResources(ResourceDictionary resources)
    {
        ApplicationAccentColorManager.ApplySystemAccent();
        var themesDictionary = new Markup.ThemesDictionary();
        var controlsDictionary = new Markup.ControlsDictionary();
        resources.MergedDictionaries.Add(themesDictionary);
        resources.MergedDictionaries.Add(controlsDictionary);
    }

    /// <summary>Checks whether a merged resource dictionary comes from this library.</summary>
    /// <param name="resources">The resources whose merged dictionaries to check.</param>
    /// <returns>True if a dictionary's source URI contains the library namespace; otherwise, false.</returns>
    private static bool HasLibraryResources(ResourceDictionary resources)
    {
        foreach (var dictionary in resources.MergedDictionaries)
        {
            if (dictionary.Source?.ToString().Contains(Appearance.ApplicationThemeManager.LibraryNamespace, StringComparison.OrdinalIgnoreCase) == true)
            {
                return true;
            }
        }

        return false;
    }
}
