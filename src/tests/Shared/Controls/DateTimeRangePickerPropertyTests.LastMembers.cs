// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;
using Border = CrissCross.Reactive.WinUI.UI.Controls.Border;
using Button = CrissCross
#if REACTIVELIST_REACTIVE
    .Reactive
#endif
    .WinUI.UI.Controls.Button;
using CalendarDatePicker = CrissCross.Reactive.WinUI.UI.Controls.CalendarDatePicker;
using GridView = CrissCross.Reactive.WinUI.UI.Controls.GridView;
using HyperlinkButton = CrissCross.Reactive.WinUI.UI.Controls.HyperlinkButton;
using Image = CrissCross.Reactive.WinUI.UI.Controls.Image;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using NumberBox = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;
using PasswordBox = CrissCross.Reactive.WinUI.UI.Controls.PasswordBox;
using PersonPicture = CrissCross.Reactive.WinUI.UI.Controls.PersonPicture;
using PersonPictureTemplateSettings = CrissCross.Reactive.WinUI.UI.Controls.PersonPictureTemplateSettings;
using ProgressRing = CrissCross.Reactive.WinUI.UI.Controls.ProgressRing;
using RatingControl = CrissCross.Reactive.WinUI.UI.Controls.RatingControl;
using SplitButton = CrissCross.Reactive.WinUI.UI.Controls.SplitButton;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;
using TextBox = CrissCross.Reactive.WinUI.UI.Controls.TextBox;
using Window = CrissCross.Reactive.WinUI.UI.Controls.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;
using Border = CrissCross.WinUI.UI.Controls.Border;
using Button = CrissCross
#if REACTIVELIST_REACTIVE
    .Reactive
#endif
    .WinUI.UI.Controls.Button;
using CalendarDatePicker = CrissCross.WinUI.UI.Controls.CalendarDatePicker;
using GridView = CrissCross.WinUI.UI.Controls.GridView;
using HyperlinkButton = CrissCross.WinUI.UI.Controls.HyperlinkButton;
using Image = CrissCross.WinUI.UI.Controls.Image;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using NumberBox = CrissCross.WinUI.UI.Controls.NumberBox;
using PasswordBox = CrissCross.WinUI.UI.Controls.PasswordBox;
using PersonPicture = CrissCross.WinUI.UI.Controls.PersonPicture;
using PersonPictureTemplateSettings = CrissCross.WinUI.UI.Controls.PersonPictureTemplateSettings;
using ProgressRing = CrissCross.WinUI.UI.Controls.ProgressRing;
using RatingControl = CrissCross.WinUI.UI.Controls.RatingControl;
using SplitButton = CrissCross.WinUI.UI.Controls.SplitButton;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;
using TextBox = CrissCross.WinUI.UI.Controls.TextBox;
using Window = CrissCross.WinUI.UI.Controls.Window;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Animation;
using CrissCross.Reactive.WPF.UI.Controls;
using Button = CrissCross
#if REACTIVELIST_REACTIVE
    .Reactive
#endif
    .WPF.UI.Controls.Button;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Animation;
using CrissCross.WPF.UI.Controls;
using Button = CrissCross
#if REACTIVELIST_REACTIVE
    .Reactive
#endif
    .WPF.UI.Controls.Button;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>DateTimeRangePicker</c>.</summary>
public sealed partial class DateTimeRangePickerPropertyTests
{
    /// <summary>The most values used in one sample.</summary>
    internal const int Most = 6;

    /// <summary>Verifies choosing a preset and applying a range can run without any preset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateRange_ToleratesNoPreset()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            // No preset name can be made from these letters, and digits would parse as preset values.
            Gen.String[Gen.Char['a', 'c'], 0, Most].Sample(
                static preset =>
                {
                    var picker = new DateTimeRangePicker();
                    var start = picker.Start;
                    var end = picker.End;
                    picker.ApplyPreset(preset);
                    picker.ApplyRange();
                    return picker.Start == start && picker.End == end;
                },
                iter: 10,
                threads: 1);
            return true;
        }
    }
}
