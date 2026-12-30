// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Interop;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;
using PersonPicture = CrissCross.Reactive.WinUI.UI.Controls.PersonPicture;
using TitleBar = CrissCross.Reactive.WinUI.UI.Controls.TitleBar;
using Window = CrissCross.Reactive.WinUI.UI.Controls.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Interop;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;
using PersonPicture = CrissCross.WinUI.UI.Controls.PersonPicture;
using TitleBar = CrissCross.WinUI.UI.Controls.TitleBar;
using Window = CrissCross.WinUI.UI.Controls.Window;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Interop;
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Interop;
using System.Windows.Media;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>DualPickerControlBase</c>.</summary>
public sealed partial class DualPickerControlBasePropertyTests
{
    /// <summary>Verifies the color states can be set on a new picker.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DualPicker_AcceptsStatesBeforeInitialization() =>
        await Assert.That(await UiProperty.Sample(
            static () => new DualPickerControlBase(),
            Gen.Double[0, 1],
            static (_, red) =>
            {
                var picker = new DualPickerControlBase();
                var state = picker.SecondColorState;
                state.RGB_R = red;
                picker.SecondColorState = state;
                picker.HintColorState = state;
                picker.ColorState = state;
                return DoubleComparison.AreClose(picker.SecondColor.RGB_R, red * byte.MaxValue)
                    && DoubleComparison.AreClose(picker.HintNotifyableColor.RGB_R, red * byte.MaxValue)
                    && DoubleComparison.AreClose(picker.Color.RGB_R, red * byte.MaxValue);
            })).IsTrue();
}
