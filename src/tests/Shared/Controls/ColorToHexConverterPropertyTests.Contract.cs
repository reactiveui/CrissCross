// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Animations;
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Converters;
using CrissCross.Reactive.WinUI.UI.Designer;
using CrissCross.Reactive.WinUI.UI.Hardware;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;
using Border = CrissCross.Reactive.WinUI.UI.Controls.Border;
using Button = Microsoft.UI.Xaml.Controls.Button;
using ContentDialogButtonClickEventArgs = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogButtonClickEventArgs;
using ContentDialogClosedEventArgs = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogClosedEventArgs;
using ContentDialogClosingEventArgs = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogClosingEventArgs;
using ContentDialogResult = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogResult;
using INavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.INavigationViewItem;
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;
using StackPanel = CrissCross.Reactive.WinUI.UI.Controls.StackPanel;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;
using TitleBar = CrissCross.Reactive.WinUI.UI.Controls.TitleBar;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Animations;
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Converters;
using CrissCross.WinUI.UI.Designer;
using CrissCross.WinUI.UI.Hardware;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;
using Border = CrissCross.WinUI.UI.Controls.Border;
using Button = Microsoft.UI.Xaml.Controls.Button;
using ContentDialogButtonClickEventArgs = CrissCross.WinUI.UI.Controls.ContentDialogButtonClickEventArgs;
using ContentDialogClosedEventArgs = CrissCross.WinUI.UI.Controls.ContentDialogClosedEventArgs;
using ContentDialogClosingEventArgs = CrissCross.WinUI.UI.Controls.ContentDialogClosingEventArgs;
using ContentDialogResult = CrissCross.WinUI.UI.Controls.ContentDialogResult;
using INavigationViewItem = CrissCross.WinUI.UI.Controls.INavigationViewItem;
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;
using StackPanel = CrissCross.WinUI.UI.Controls.StackPanel;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;
using TitleBar = CrissCross.WinUI.UI.Controls.TitleBar;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Animations;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Converters;
using CrissCross.Reactive.WPF.UI.Designer;
using CrissCross.Reactive.WPF.UI.Hardware;
using Button = System.Windows.Controls.Button;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Animations;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Converters;
using CrissCross.WPF.UI.Designer;
using CrissCross.WPF.UI.Hardware;
using Button = System.Windows.Controls.Button;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ColorToHexConverter</c>.</summary>
#if CRISSCROSS_WINUI
public sealed partial class ColorToHexConverterPropertyTests
#else
public sealed class ColorToHexConverterPropertyTests
#endif
{
    /// <summary>The most values used in one sample.</summary>
    internal const int Most = 6;

    /// <summary>Verifies colors convert to hex text and back with and without alpha.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorToHex_RoundTripsWithoutAlpha()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(UiValues.AnyColor, Gen.Bool.Array[0, Most], Drawn.Of).Sample(
                static (color, toggles) =>
                {
                    var converter = new ColorToHexConverter();
                    var raised = 0;
                    var expected = 0;
                    converter.OnShowAlphaChange += (_, _) => raised++;
                    foreach (var toggle in toggles)
                    {
                        expected += converter.ShowAlpha == toggle ? 0 : 1;
                        converter.SetValue(ColorToHexConverter.ShowAlphaProperty, toggle);
                    }

                    converter.RaiseShowAlphaChange();
                    var text = (string)ColorToHexConverter.ConvertNoAlpha(color);
                    var back = (Color)ColorToHexConverter.ConvertBackNoAlpha(text);
                    return raised == expected + 1 && back.R == color.R && back.G == color.G && back.B == color.B
                        && back.A == byte.MaxValue;
                },
                iter: 30,
                threads: 1);
            return true;
        }
    }
}
