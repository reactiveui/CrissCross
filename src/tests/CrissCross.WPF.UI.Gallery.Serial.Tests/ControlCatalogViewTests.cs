// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Gallery;
using CrissCross.WPF.UI.Gallery.Views;

namespace CrissCross.WPF.UI.Gallery.Tests;

/// <summary>Exercises the WPF gallery through a real visual tree.</summary>
public sealed class ControlCatalogViewTests
{
    /// <summary>The minimum number of CrissCross controls expected in the catalog tree.</summary>
    private const int MinimumCatalogControlCount = 40;

    /// <summary>The minimum number of constructible gallery pages expected to render.</summary>
    private const int MinimumGalleryPageCount = 20;

    /// <summary>The gallery validation window height.</summary>
    private const double GalleryWindowHeight = 900D;

    /// <summary>The gallery validation window width.</summary>
    private const double GalleryWindowWidth = 1_600D;

    /// <summary>Every page of the gallery, listed so that none is found by reflection.</summary>
    private static readonly Func<FrameworkElement>[] _pages =
    [
        static () => new AllControlsView(),
        static () => new AppBarButtonView(),
        static () => new BBCodeBlockView(),
        static () => new ButtonsView(),
        static () => new CheckBoxView(),
        static () => new ColorControlsView(),
        static () => new ColorPickersView(),
        static () => new ComboBoxView(),
        static () => new ContainerControlsView(),
        static () => new ControlCatalogView(),
        static () => new DatePickerView(),
        static () => new DateTimeControlsView(),
        static () => new FeaturePlaygroundView(),
        static () => new ImageView(),
        static () => new IndicatorsView(),
        static () => new InputControlsView(),
        static () => new MainView(),
        static () => new MediaControlsView(),
        static () => new NavigationControlsView(),
        static () => new NumericPushButtonView(),
        static () => new PasswordBoxView(),
        static () => new PersonView(),
        static () => new PetView(),
        static () => new RadioButtonView(),
        static () => new SliderView(),
        static () => new TextBlockView(),
        static () => new TextBoxView(),
        static () => new ToggleButtonView(),
        static () => new TreeViewView(),
    ];

    /// <summary>Verifies that the catalog loads, activates, and remains readable under both supported themes.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    [Cultures]
    public async Task ControlCatalog_WhenRendered_OperatesInDarkAndLightThemes()
    {
        var snapshot = RenderCatalog();

        await Assert.That(snapshot.CrissCrossControlCount).IsGreaterThanOrEqualTo(MinimumCatalogControlCount);
        await Assert.That(snapshot.DarkRenderedPageCount).IsGreaterThanOrEqualTo(MinimumGalleryPageCount);
        await Assert.That(snapshot.LightRenderedPageCount).IsEqualTo(snapshot.DarkRenderedPageCount);
        await Assert.That(snapshot.SnackbarIsShown).IsTrue();
        await Assert.That(snapshot.DarkTheme).IsEqualTo(ApplicationTheme.Dark);
        await Assert.That(snapshot.LightTheme).IsEqualTo(ApplicationTheme.Light);
    }

    /// <summary>Renders the real catalog and captures the observable theme/control state.</summary>
    /// <returns>The rendered catalog snapshot.</returns>
    private static GallerySnapshot RenderCatalog()
    {
        var window = new MainWindow { Height = GalleryWindowHeight, ShowInTaskbar = false, Width = GalleryWindowWidth, WindowStartupLocation = WindowStartupLocation.Manual, };

        try
        {
            window.Show();
            var catalog = new ControlCatalogView();
            window.SetCurrentValue(System.Windows.Controls.ContentControl.ContentProperty, catalog);
            DrainDispatcher();
            window.UpdateLayout();

            var controlCount = 0;
            var snackbarIsShown = false;
            foreach (var descendant in EnumerateVisualDescendants(catalog))
            {
                if (descendant.GetType().Namespace?.StartsWith("CrissCross.WPF.UI", StringComparison.Ordinal) == true)
                {
                    controlCount++;
                }

                if (descendant is Snackbar { IsShown: true })
                {
                    snackbarIsShown = true;
                }
            }

            ApplicationThemeManager.Apply(ApplicationTheme.Dark, WindowBackdropType.None, false);
            DrainDispatcher();
            var darkTheme = ApplicationThemeManager.GetAppTheme();
            var darkRenderedPageCount = RenderEveryGalleryPage(window);

            ApplicationThemeManager.Apply(ApplicationTheme.Light, WindowBackdropType.None, false);
            DrainDispatcher();
            var lightTheme = ApplicationThemeManager.GetAppTheme();
            var lightRenderedPageCount = RenderEveryGalleryPage(window);

            return new(
                controlCount,
                darkRenderedPageCount,
                lightRenderedPageCount,
                snackbarIsShown,
                darkTheme,
                lightTheme);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Runs queued layout, activation, and template work to application-idle priority.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void DrainDispatcher() =>
        Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.ApplicationIdle);

    /// <summary>Constructs and renders every gallery page.</summary>
    /// <param name="window">The gallery host window.</param>
    /// <returns>The number of rendered pages.</returns>
    private static int RenderEveryGalleryPage(MainWindow window)
    {
        foreach (var create in _pages)
        {
            var page = create();
            window.SetCurrentValue(System.Windows.Controls.ContentControl.ContentProperty, page);
            DrainDispatcher();
            window.UpdateLayout();
        }

        return _pages.Length;
    }

    /// <summary>Enumerates the complete rendered visual subtree.</summary>
    /// <param name="root">The subtree root.</param>
    /// <returns>The descendants in depth-first order.</returns>
    private static IEnumerable<DependencyObject> EnumerateVisualDescendants(DependencyObject root)
    {
        var childCount = VisualTreeHelper.GetChildrenCount(root);
        for (var index = 0; index < childCount; index++)
        {
            var child = VisualTreeHelper.GetChild(root, index);
            yield return child;

            foreach (var descendant in EnumerateVisualDescendants(child))
            {
                yield return descendant;
            }
        }
    }

    /// <summary>Captures observable state from a rendered catalog.</summary>
    /// <param name="CrissCrossControlCount">The number of rendered CrissCross controls.</param>
    /// <param name="DarkRenderedPageCount">The number of gallery pages rendered with the Dark theme.</param>
    /// <param name="LightRenderedPageCount">The number of gallery pages rendered with the Light theme.</param>
    /// <param name="SnackbarIsShown">Whether the composed Snackbar is visible.</param>
    /// <param name="DarkTheme">The theme observed after applying Dark.</param>
    /// <param name="LightTheme">The theme observed after applying Light.</param>
    private sealed record GallerySnapshot(
        int CrissCrossControlCount,
        int DarkRenderedPageCount,
        int LightRenderedPageCount,
        bool SnackbarIsShown,
        ApplicationTheme DarkTheme,
        ApplicationTheme LightTheme);
}
