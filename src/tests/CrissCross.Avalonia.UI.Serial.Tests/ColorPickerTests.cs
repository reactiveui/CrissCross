// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Border = Avalonia.Controls.Border;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for the kept preview brush of <see cref="ColorPicker"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ColorPickerTests
{
    /// <summary>The preview keeps its brush until the color changes or another brush was put there.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Preview_KeepsItsBrushForTheSameColor()
    {
        var picker = new ColorPicker { Color = Colors.Red };
        using var host = new ControlHost(picker);
        var preview = host.Find<Border>("PART_ColorPreview");
        var shown = preview.Background;

        picker.IsAlphaEnabled = !picker.IsAlphaEnabled;
        await Assert.That(ReferenceEquals(preview.Background, shown)).IsTrue();

        preview.Background = Brushes.Black;
        picker.IsAlphaEnabled = !picker.IsAlphaEnabled;
        await Assert.That(((ISolidColorBrush)preview.Background!).Color).IsEqualTo(Colors.Red);

        picker.Color = Colors.Blue;
        await Assert.That(((ISolidColorBrush)preview.Background!).Color).IsEqualTo(Colors.Blue);
    }
}
