// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the change event of <c>StandardColorPicker</c>.</summary>
public sealed partial class StandardColorPickerPropertyTests
{
    /// <summary>The change event is raised for a new selected colour until the handler is removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorChanged_IsRaisedUntilRemoved()
    {
        StandardColorPicker picker = new();
        var raised = 0;
        EventHandler<RoutedEventArgs> handler = (_, _) => raised++;
        picker.ColorChanged += handler;
        picker.SelectedColor = Colors.Red;
        picker.Color.RGB_G = byte.MaxValue;
        var heard = raised;
        picker.ColorChanged -= handler;
        picker.Color.RGB_B = byte.MaxValue;
        await Assert.That(heard > 0).IsTrue();
        await Assert.That(raised).IsEqualTo(heard);
    }
}
