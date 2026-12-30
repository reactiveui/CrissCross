// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
using CrissCross.Reactive.Avalonia.UI.Storage;
using BarControl = CrissCross.Reactive.Avalonia.UI.Controls.AppBar;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.BBCode;
using CrissCross.Avalonia.UI.Storage;
using BarControl = CrissCross.Avalonia.UI.Controls.AppBar;
#endif
using static CrissCross.Avalonia.UI.Tests.AbsentPartPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ColorPicker</c>.</summary>
public sealed partial class ColorPickerPropertyTests
{
    /// <summary>Checks a colour picker given a new template stops listening to the sliders of the old one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ColorPicker_StopsListeningToAReplacedTemplate()
    {
        Gen.Int[1, byte.MaxValue].Sample(
            static value =>
            {
                List<global::Avalonia.Controls.Slider> made = [];
                global::Avalonia.Controls.Templates.FuncControlTemplate<ColorPicker> Template() => new((_, scope) =>
                {
                    var red = new global::Avalonia.Controls.Slider { Name = "PART_RedSlider", Maximum = byte.MaxValue };
                    made.Add(red);
                    scope.Register(red.Name, red);
                    return red;
                });
                var picker = new ColorPicker { Template = Template() };
                using var host = new ControlHost(picker);
                picker.Template = Template();
                picker.ApplyTemplate();
                Dispatcher.UIThread.RunJobs();
                var held = picker.Red;
                made[0].Value = held == value ? value - 1 : value;
                return made.Count == 2 && picker.Red == held;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new ColorPicker().Red).IsEqualTo(new ColorPicker().Red);
    }
}
