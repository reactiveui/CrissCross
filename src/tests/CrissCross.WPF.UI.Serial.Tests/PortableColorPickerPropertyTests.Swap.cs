// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Checks swapping the colours of <c>PortableColorPicker</c>.</summary>
public sealed partial class PortableColorPickerPropertyTests
{
    /// <summary>Swapping exchanges the colours, and the hint colour can become the main one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SwapColors_ExchangesTheColors()
    {
        PortableColorPicker picker = new() { SelectedColor = Colors.Red, SecondaryColor = Colors.Blue, HintColor = Colors.Green };
        picker.SwapColors();
        var swapped = picker.SelectedColor == Colors.Blue && picker.SecondaryColor == Colors.Red;
        picker.SetMainColorFromHintColor();
        await Assert.That(swapped && picker.SelectedColor == Colors.Green).IsTrue();
    }
}
