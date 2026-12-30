// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CsCheck;
using Microsoft.UI.Xaml.Media;
#if REACTIVE_SHIM
using NativeButton = Microsoft.UI.Xaml.Controls.Button;
using NativeControl = Microsoft.UI.Xaml.Controls.Control;
using NumberPad = CrissCross.Reactive.WinUI.UI.Controls.NumberPad;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NativeButton = Microsoft.UI.Xaml.Controls.Button;
using NativeControl = Microsoft.UI.Xaml.Controls.Control;
using NumberPad = CrissCross.WinUI.UI.Controls.NumberPad;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>NumberPad</c>.</summary>
public sealed partial class NumberPadPropertyTests
{
    /// <summary>A number above any that the digits of a sample make.</summary>
    private const double LargestEntry = 1_000_000_000D;

    /// <summary>The mask settings keep every written value in their dependency properties.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaskSettings_RoundTripThroughTheirDependencyProperties() =>
        await Assert.That(await UiProperty.Sample(
            static () => new NumberPad(Owner()),
            Gen.Select(Gen.Bool, Gen.Bool.Nullable(), Gen.Int[0, 255], Drawn.Of),
            static (pad, input) =>
            {
                var (hide, themed, shade) = input;
                var brush = new SolidColorBrush(Windows.UI.Color.FromArgb(byte.MaxValue, (byte)shade, 0, 0));
                pad.HideMask = hide;
                pad.UseCrissCrossThemeManager = themed;
                pad.MaskColor = brush;
                return pad.HideMask == hide && Equals(pad.GetValue(NumberPad.HideMaskProperty), hide)
                    && pad.UseCrissCrossThemeManager == themed
                    && Equals(pad.GetValue(NumberPad.UseCrissCrossThemeManagerProperty), themed)
                    && ReferenceEquals(pad.MaskColor, brush) && ReferenceEquals(pad.GetValue(NumberPad.MaskColorProperty), brush);
            })).IsTrue();

    /// <summary>A key pressed on a button of the pad types the same as the key sent to the template command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task DigitPress_TypesWhatTheTemplateCommandTypes() =>
        await Assert.That(static () => Gen.Int[0, 9].Array[1, 6].Sample(
                static digits =>
                {
                    using var pressed = new PressedPad(Owner());
                    using var commanded = new NumberPad(Owner());
                    var command = (ICommand)commanded.TemplateButtonCommand;
                    foreach (var digit in digits)
                    {
                        pressed.Press(new NativeButton { Tag = digit });
                        command.Execute(digit.ToString(System.Globalization.CultureInfo.InvariantCulture));
                    }

                    return pressed.Value.Text == commanded.Value.Text
                        && ReferenceEquals(commanded.GetValue(NumberPad.TemplateButtonCommandProperty), command);
                },
                iter: 10,
                threads: 1)).ThrowsNothing();

    /// <summary>Disposing any number of times enables the owner again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_EnablesTheOwnerAgain() =>
        await Assert.That(static () => Gen.Int[1, 3].Sample(
                static times =>
                {
                    var owner = Owner();
                    var pad = new NumberPad(owner);
                    var started = !owner.IsEnabled;
                    for (var index = 0; index < times; index++)
                    {
                        pad.Dispose();
                    }

                    return started && owner.IsEnabled;
                },
                iter: 10,
                threads: 1)).ThrowsNothing();

    /// <summary>A shown pad puts its value box in the template.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_PlacesTheValueBox() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Int[200, 400],
            static (panel, width) =>
            {
                using var pad = new NumberPad(Owner()) { Width = width };
                return ShownSamples.Place(panel, pad) && Microsoft.UI.Xaml.Media.VisualTreeHelper.GetParent(pad.Value) is not null;
            })).IsTrue();

    /// <summary>Creates an owner that accepts any small number.</summary>
    /// <returns>The owner.</returns>
    private static SharedWithWpf.NumberPadPropertyTests.KeypadOwner Owner() =>
        new() { Minimum = 0, Maximum = LargestEntry };

    /// <summary>Exposes the protected key press.</summary>
    private sealed class PressedPad : NumberPad
    {
        /// <summary>Initializes a new instance of the <see cref="PressedPad"/> class.</summary>
        /// <param name="owner">The owner.</param>
        internal PressedPad(SharedWithWpf.NumberPadPropertyTests.KeypadOwner owner)
            : base(owner)
        {
        }

        /// <summary>Presses a button of the pad.</summary>
        /// <param name="sender">The button.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Press(object sender) => DigitPress(sender, new());
    }
}
