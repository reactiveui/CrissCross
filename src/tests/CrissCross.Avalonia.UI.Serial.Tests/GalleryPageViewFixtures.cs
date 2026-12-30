// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Styling;
using CrissCross.Avalonia.UI.Gallery.Views.Pages;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the gallery page view tests share.</summary>
internal static class GalleryPageViewFixtures
{
    /// <summary>The number of catalog pages rendered for each theme.</summary>
    internal const int GalleryPageCount = 15;

    /// <summary>Creates and verifies every page for a requested theme variant.</summary>
    /// <param name="themeVariant">The requested theme variant.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    internal static async Task AssertPagesInitializeAsync(ThemeVariant themeVariant)
    {
        Control[] pages =
        [
            new BBCodeBlockPageView(),
            new ButtonsPageView(),
            new CheckBoxPageView(),
            new ColorPickerPageView(),
            new ComboBoxPageView(),
            new ControlCatalogPageView(),
            new DatePickerPageView(),
            new FeaturePlaygroundPageView(),
            new HomePageView(),
            new IndustrialPageView(),
            new InputPageView(),
            new ProgressPageView(),
            new RadioButtonPageView(),
            new SliderPageView(),
            new WorkflowPageView(),
        ];

        await Assert.That(pages.Length).IsEqualTo(GalleryPageCount);
        foreach (var page in pages)
        {
            var scope = new ThemeVariantScope { RequestedThemeVariant = themeVariant, Child = page };
            await Assert.That(page.ActualThemeVariant).IsSameReferenceAs(themeVariant);
            scope.Child = null;
        }
    }
}
