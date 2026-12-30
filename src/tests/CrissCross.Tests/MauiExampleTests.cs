// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Tests.GallerySource;

namespace CrissCross.Tests;

/// <summary>Checks the source of the Maui example's control gallery.</summary>
public sealed class MauiExampleTests
{
    /// <summary>Provides the ViewModels directory name.</summary>
    private const string ViewModelsDirectory = "ViewModels";

    /// <summary>Provides the Views directory name.</summary>
    private const string ViewsDirectory = "Views";

    /// <summary>Provides the reactive command factory marker.</summary>
    private const string ReactiveCommandFactoryMarker = "ReactiveCommand.CreateFromTask";

    /// <summary>Provides the observable property helper marker.</summary>
    private const string ObservablePropertyHelperMarker = "ObservableAsPropertyHelper";

    /// <summary>Verifies that the MAUI gallery includes shared styles and notes for its supported platforms.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task MauiExample_IncludesUiGalleryWithSharedStylesAndPlatformNotes()
    {
        var viewModel = ReadSource(MauiExampleProject, ViewModelsDirectory, "ControlsGalleryViewModel.cs");
        var view = ReadSource(MauiExampleProject, ViewsDirectory, "ControlsGalleryView.xaml");
        var app = ReadSource(MauiExampleProject, "App.xaml.cs");
        var project = ReadSource(MauiExampleProject, "CrissCross.Maui.Example.csproj");

        await Assert.That(viewModel).Contains(ReactiveCommandFactoryMarker);
        await Assert.That(viewModel).Contains(ObservablePropertyHelperMarker);
        await Assert.That(viewModel).Contains("OperatingSystem.IsAndroid");
        await Assert.That(view).Contains("mauiui:CommandButton");
        await Assert.That(view).Contains("mauiui:BusyOverlay");
        await Assert.That(view).Contains("mauiui:SearchBox");
        await Assert.That(view).Contains("mauiui:ThemeSwitcher");
        await Assert.That(viewModel).Contains("supportsHighContrast: true");
        await Assert.That(viewModel).Contains("UseCrissCrossMauiUiResources(ThemeState)");
        await Assert.That(viewModel).Contains("Application.Current?.RequestedTheme");
        await Assert.That(view).Contains("mauiui:DataPager");
        await Assert.That(view).Contains("mauiui:DateTimeRangePicker");
        await Assert.That(view).Contains("mauiui:SegmentedControl");
        await Assert.That(view).Contains("mauiui:ChipGroup");
        await Assert.That(view).Contains("mauiui:Stepper");
        await Assert.That(view).Contains("mauiui:ProcessValueIndicator");
        await Assert.That(app).Contains("UseCrissCrossMauiUiResources");
        await Assert.That(project).Contains("CrissCross.Maui.UI.csproj");
    }
}
