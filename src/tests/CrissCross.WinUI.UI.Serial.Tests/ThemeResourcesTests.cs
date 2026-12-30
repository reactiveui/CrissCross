// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Border = Microsoft.UI.Xaml.Controls.Border;

#if REACTIVE_SHIM
using ThemeResources = CrissCross.Reactive.WinUI.UI.Controls.ThemeResources;
using UiApplication = CrissCross.Reactive.WinUI.UI.UiApplication;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ThemeResources = CrissCross.WinUI.UI.Controls.ThemeResources;
using UiApplication = CrissCross.WinUI.UI.UiApplication;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks which theme's resource an element gets.</summary>
public sealed class ThemeResourcesTests
{
    /// <summary>The name of the test resource.</summary>
    private const string ResourceName = "ThemeResourcesTestValue";

    /// <summary>A light element gets the light resource, and any other the default one.</summary>
    /// <param name="requested">The theme of the element.</param>
    /// <param name="expected">The value of that theme.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(ElementTheme.Light, "light")]
    [Arguments(ElementTheme.Dark, "default")]
    public async Task Find_TakesTheThemeOfTheElement(ElementTheme requested, string expected)
    {
        var themed = new ResourceDictionary();
        themed.ThemeDictionaries["Light"] = new ResourceDictionary { [ResourceName] = "light" };
        themed.ThemeDictionaries["Default"] = new ResourceDictionary { [ResourceName] = "default" };
        var merged = UiApplication.Current.Resources.MergedDictionaries;
        merged.Add(themed);
        try
        {
            var element = new Border { RequestedTheme = requested };
            object? found = null;
            await TestWindow.Show(element, () => found = ThemeResources.Find(element, ResourceName));

            await Assert.That(found).IsEqualTo(expected);
        }
        finally
        {
            _ = merged.Remove(themed);
        }
    }
}
