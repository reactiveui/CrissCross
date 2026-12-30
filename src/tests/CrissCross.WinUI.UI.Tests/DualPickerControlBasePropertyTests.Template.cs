// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Markup;
using NativeTemplate = Microsoft.UI.Xaml.Controls.ControlTemplate;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.DualPickerControlBase;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.DualPickerControlBase;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks templating of <c>DualPickerControlBase</c>.</summary>
public sealed partial class DualPickerControlBasePropertyTests
{
    /// <summary>Applying a template keeps the selected colour, and the colour model then agrees with it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_KeepsTheColorAndItsModel() =>
        await Assert.That(await ShownSamples.Sample(
            UiValues.AnyColor,
            static (panel, color) =>
            {
                var picker = new Subject
                {
                    Template = (NativeTemplate)XamlReader.Load("<ControlTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\"><Grid /></ControlTemplate>"),
                };
                picker.SelectedColor = color;
                _ = ShownSamples.Place(panel, picker);
                return picker.SelectedColor == color && picker.Color is not null && Math.Abs(picker.Color.RGB_R - color.R) < 1D;
            })).IsTrue();
}
