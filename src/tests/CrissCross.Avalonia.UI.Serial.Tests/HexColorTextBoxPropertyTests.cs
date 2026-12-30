// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Animations;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Reactive.Avalonia.UI.Converters;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="HexColorTextBox"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class HexColorTextBoxPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>Color</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Color_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new HexColorTextBox()),
            Gen.UInt.Select(global::Avalonia.Media.Color.FromUInt32),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Color = value;
                return EqualityComparer<global::Avalonia.Media.Color>.Default.Equals(
                    target.Color,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(HexColorTextBox.ColorProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(HexColorTextBox.ColorProperty.Name).IsEqualTo(nameof(HexColorTextBox.Color));
    }

    /// <summary>The placeholder and the clear button follow the text, the focus and the template button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateButtonCommand_ClearsTheTextTheBoxShows()
    {
        var box = new HexColorTextBox { ClearButtonEnabled = true };
        var other = new global::Avalonia.Controls.Button();
        using ControlHost host = new(new global::Avalonia.Controls.StackPanel { Children = { box, other } });
        box.PlaceholderEnabled = false;
        var hidden = box.CurrentPlaceholderEnabled;
        box.PlaceholderEnabled = true;
        box.Text = "#102030";
        _ = box.Focus();
        var focused = box.ShowClearButton;
        _ = other.Focus();
        var blurred = box.ShowClearButton;

        box.TemplateButtonCommand!.Execute(null);

        await Assert.That(hidden).IsFalse();
        await Assert.That(focused).IsTrue();
        await Assert.That(blurred).IsFalse();
        await Assert.That(box.Text).IsEqualTo(string.Empty);
    }
}
