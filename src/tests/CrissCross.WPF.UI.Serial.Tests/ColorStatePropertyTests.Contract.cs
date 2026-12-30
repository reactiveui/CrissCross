// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Animations;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Converters;
using CrissCross.Reactive.WPF.UI.Designer;
using CrissCross.Reactive.WPF.UI.Hardware;
using CsCheck;
using Button = System.Windows.Controls.Button;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Animations;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Converters;
using CrissCross.WPF.UI.Designer;
using CrissCross.WPF.UI.Hardware;
using CsCheck;
using Button = System.Windows.Controls.Button;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>ColorState</c>.</summary>
public sealed partial class ColorStatePropertyTests
{
    /// <summary>Verifies every control keeps what it is given through its contract.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Contracts_KeepTheirValues()
    {
        Gen.Select(Gen.Enum<ControlAppearance>(), UiValues.AnyColor, Drawn.Of).Sample(
            static (appearance, color) =>
            {
                IAppearanceControl[] painted = [new Badge(), new Controls.Button()];
                IIconControl[] iconic = [new CardControl(), new Controls.Button(), new AutoSuggestBox()];
                var source = new PickerControlBase { SelectedColor = color };
                var dual = new DualPickerControlBase();
                IColorStateStorage[] pickers = [new PickerControlBase(), dual];
                IHintColorStateStorage[] hints = [dual];
                var icon = new SymbolIcon(SymbolRegular.Add24);
                var kept = true;
                foreach (var control in painted)
                {
                    control.Appearance = appearance;
                    kept &= control.Appearance == appearance;
                }

                foreach (var control in iconic)
                {
                    control.Icon = icon;
                    kept &= ReferenceEquals(control.Icon, icon);
                }

                foreach (var picker in pickers)
                {
                    picker.ColorState = source.ColorState;
                    kept &= picker.ColorState.Equals(source.ColorState);
                }

                foreach (var hint in hints)
                {
                    hint.HintColorState = source.ColorState;
                    kept &= hint.HintColorState.Equals(source.ColorState);
                }

                return kept;
            },
            iter: 20,
            threads: 1);
        IDpiAwareControl[] aware = [];

        // A title bar reads the theme when it is initialized; a border reads it when it is built.
        var bar = new TitleBar();
        bar.BeginInit();
        bar.EndInit();
        IThemeControl[] themed = [new ClientAreaBorder(), bar];
        INavigationViewItem[] items = [new NavigationViewItem()];
        var described = aware.Length == 0;
        foreach (var control in themed)
        {
            described &= control.ApplicationTheme == ApplicationThemeManager.GetAppTheme();
        }

        foreach (var item in items)
        {
            described &= !string.IsNullOrEmpty(item.Id) && item.MenuItems.Count == 0 && !item.IsActive;
        }

        await Assert.That(described).IsTrue();
    }
}
