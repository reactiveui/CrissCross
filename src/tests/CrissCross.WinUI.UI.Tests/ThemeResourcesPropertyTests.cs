// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json;
using CsCheck;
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

/// <summary>Checks the rules of <c>ThemeResources</c>.</summary>
public sealed class ThemeResourcesPropertyTests
{
    /// <summary>The last merged dictionary that has the key answers, and else the dictionary itself.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_GivesTheLastHolderOfTheKey() =>
        await Assert.That(await UiProperty.Sample(
            static () => 0,
            Gen.Select(Gen.Bool.Array[0, 4], Gen.Bool, Drawn.Of),
            static (_, value) =>
            {
                const string Key = "key";
                var (holders, hasOwn) = value;
                var resources = new ResourceDictionary();
                if (hasOwn)
                {
                    resources[Key] = -1;
                }

                var expected = hasOwn ? -1 : (int?)null;
                for (var i = 0; i < holders.Length; i++)
                {
                    var merged = new ResourceDictionary();
                    if (holders[i])
                    {
                        merged[Key] = i;
                        expected = i;
                    }

                    resources.MergedDictionaries.Add(merged);
                }

                return Equals(ThemeResources.Find(resources, "Light", Key), (object?)expected);
            })).IsTrue();
}
