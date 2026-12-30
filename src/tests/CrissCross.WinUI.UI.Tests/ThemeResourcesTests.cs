// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Animations;
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;
using CrissCross.Reactive.WinUI.UI.Hardware;
using CrissCross.Reactive.WinUI.UI.Markup;
using CrissCross.Reactive.WinUI.UI.Storage;
using CrissCross.Reactive.WinUI.UI.TaskBar;
using Border = Microsoft.UI.Xaml.Controls.Border;
using FontIcon = Microsoft.UI.Xaml.Controls.FontIcon;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Image = Microsoft.UI.Xaml.Controls.Image;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Animations;
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.BBCode;
using CrissCross.WinUI.UI.Hardware;
using CrissCross.WinUI.UI.Markup;
using CrissCross.WinUI.UI.Storage;
using CrissCross.WinUI.UI.TaskBar;
using Border = Microsoft.UI.Xaml.Controls.Border;
using FontIcon = Microsoft.UI.Xaml.Controls.FontIcon;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Image = Microsoft.UI.Xaml.Controls.Image;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ThemeResources</c>.</summary>
public sealed class ThemeResourcesTests
{
    /// <summary>The theme looked for.</summary>
    private const string Theme = "Light";

    /// <summary>A theme's resource comes before the plain one, and a later merged dictionary before an earlier one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_LooksInMergedThenThemeThenOwn()
    {
        const string Key = "key";
        var resources = new ResourceDictionary { [Key] = "own" };
        var own = Equals(ThemeResources.Find(resources, Theme, Key), "own");
        resources.ThemeDictionaries[Theme] = new ResourceDictionary { [Key] = "themed" };
        var themed = Equals(ThemeResources.Find(resources, Theme, Key), "themed");
        resources.MergedDictionaries.Add(new() { [Key] = "first" });
        resources.MergedDictionaries.Add(new() { [Key] = "second" });
        await Assert.That((own && themed && Equals(ThemeResources.Find(resources, Theme, Key), "second") && ThemeResources.Find(resources, Theme, "absent") is null)).IsTrue();
    }
}
