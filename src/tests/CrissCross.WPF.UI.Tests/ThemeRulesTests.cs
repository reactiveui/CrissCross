// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
using CrissCross.Reactive.WPF.UI.Extensions;
using CrissCross.Reactive.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.BBCode;
using CrissCross.WPF.UI.Extensions;
using CrissCross.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ThemeRules</c>.</summary>
public sealed class ThemeRulesTests
{
    /// <summary>A Windows theme no rule knows counts as light, and a dictionary names its theme in its address.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Themes_AreReadFromNames()
    {
        await Assert.That(ThemeRules.ToApplicationTheme(SystemTheme.Unknown)).IsEqualTo(ApplicationTheme.Light);
        await Assert.That(ThemeRules.ToApplicationTheme(SystemTheme.Glow)).IsEqualTo(ApplicationTheme.Dark);
        await Assert.That(ThemeRules.FromDictionaryAddress(" themes/HC1.xaml ")).IsEqualTo(ApplicationTheme.HighContrast);
        await Assert.That(ThemeRules.ThemeName(ApplicationTheme.Dark, SystemTheme.Light, "other")).IsEqualTo("Dark");
    }
}
