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

/// <summary>Checks <c>AccentThemeWriter</c>.</summary>
public sealed class AccentThemeWriterTests
{
    /// <summary>The red channel of the sample color.</summary>
    private const byte Red = 1;

    /// <summary>The green channel of the sample color.</summary>
    private const byte Green = 2;

    /// <summary>The blue channel of the sample color.</summary>
    private const byte Blue = 3;

    /// <summary>The accent reaches the brushes of a theme that has the accent, and no other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Write_ColorsTheAccentBrushes()
    {
        var color = Color.FromArgb(byte.MaxValue, Red, Green, Blue);
        var brush = new SolidColorBrush();
        var other = new SolidColorBrush();
        var theme = new ResourceDictionary { [AccentThemeWriter.PrimaryKey] = default(Color), ["BadgeBackground"] = brush };
        var plain = new ResourceDictionary { ["BadgeBackground"] = other };
        var merged = new ResourceDictionary();
        merged.ThemeDictionaries["Light"] = theme;
        merged.ThemeDictionaries["Default"] = plain;
        var resources = new ResourceDictionary { [AccentThemeWriter.PrimaryKey] = color };
        resources.MergedDictionaries.Add(merged);
        AccentThemeWriter.Write(resources);
        await Assert.That((brush.Color == color && other.Color == default(Color) && Equals(theme[AccentThemeWriter.PrimaryKey], color))).IsTrue();
    }
}
