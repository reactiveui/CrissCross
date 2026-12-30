// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>DateTimePicker</c>.</summary>
public sealed partial class DateTimePickerPropertyTests
{
    /// <summary>A time field with nothing selected reads as zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemText_ReadsNothingAsZero() =>
        await Assert.That(DateTimePicker.ItemText(null) == "0"
            && DateTimePicker.ItemText(new ComboBoxItem()) == "0"
            && DateTimePicker.ItemText(new ComboBoxItem { Content = "7" }) == "7").IsTrue();
}
