// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Tests.GallerySource;

namespace CrissCross.Tests;

/// <summary>Checks the source of the WPF gallery.</summary>
public sealed class WpfGalleryTests
{
    /// <summary>Provides the ViewModels directory name.</summary>
    private const string ViewModelsDirectory = "ViewModels";

    /// <summary>Provides the Views directory name.</summary>
    private const string ViewsDirectory = "Views";

    /// <summary>Provides the reactive command factory marker.</summary>
    private const string ReactiveCommandFactoryMarker = "ReactiveCommand.CreateFromTask";

    /// <summary>Provides the observable property helper marker.</summary>
    private const string ObservablePropertyHelperMarker = "ObservableAsPropertyHelper";

    /// <summary>Verifies that the WPF gallery includes the reactive playground's view and command examples.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task WpfGallery_IncludesCompleteReactiveFeaturePlayground()
    {
        var viewModel = ReadSource(WpfGalleryProject, ViewModelsDirectory, "FeaturePlaygroundViewModel.cs");
        var view = ReadSource(WpfGalleryProject, ViewsDirectory, "FeaturePlaygroundView.xaml");
        var navigation = ReadSource(WpfGalleryProject, ViewModelsDirectory, "MainWindowViewModel.cs");

        await Assert.That(viewModel).Contains(ReactiveCommandFactoryMarker);
        await Assert.That(viewModel).Contains(ObservablePropertyHelperMarker);
        await Assert.That(view).Contains("ui:CommandButton");
        await Assert.That(view).Contains("ui:BusyOverlay");
        await Assert.That(view).Contains("ui:SearchBox");
        await Assert.That(view).Contains("ui:ThemeSwitcher");
        await Assert.That(view).Contains("ui:DataPager");
        await Assert.That(view).Contains("ui:DateTimeRangePicker");
        await Assert.That(view).Contains("ui:SegmentedControl");
        await Assert.That(view).Contains("ui:Stepper");
        await Assert.That(navigation).Contains("FeaturePlaygroundViewModel");
    }

    /// <summary>Verifies that the WPF gallery instantiates its curated constructible control catalog.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task WpfGallery_ControlCatalog_DemonstratesConstructibleControlSurface()
    {
        var viewModel = ReadSource(WpfGalleryProject, ViewModelsDirectory, "ControlCatalogViewModel.cs");
        var view = ReadSource(WpfGalleryProject, ViewsDirectory, "ControlCatalogView.xaml");
        var navigation = ReadSource(WpfGalleryProject, ViewModelsDirectory, "MainWindowViewModel.cs");
        var allControls = ReadSource(WpfGalleryProject, ViewModelsDirectory, "AllControlsViewModel.cs");
        var documentation = ReadSource("..", "docs", "controls", "wpf.md");

        await Assert.That(viewModel).Contains("ReactiveCommand.Create");
        await Assert.That(viewModel).Contains("RaiseAndSetIfChanged");
        await Assert.That(view).Contains("{DynamicResource TextFillColorSecondaryBrush}");
        await Assert.That(view).Contains("ui:AlarmBanner");
        await Assert.That(view).Contains("ui:AutoSuggestBox");
        await Assert.That(view).Contains("ui:CardExpander");
        await Assert.That(view).Contains("ui:ChipGroup");
        await Assert.That(view).Contains("ui:DataPager");
        await Assert.That(view).Contains("ui:NavigationView");
        await Assert.That(view).Contains("ui:PropertyGridLite");
        await Assert.That(view).Contains("ui:TreeGrid");
        await Assert.That(view).Contains("ui:VirtualizingItemsControl");
        await Assert.That(view).Contains("ui:CircularGauge");
        await Assert.That(view).Contains("ui:PersonPicture");
        await Assert.That(view).Contains("ui:ThemeSwitcher");
        await Assert.That(navigation).Contains("ControlCatalogViewModel");
        await Assert.That(allControls).Contains("ControlCatalogCommand");
        await Assert.That(documentation).Contains("`TreeGrid`");
    }
}
