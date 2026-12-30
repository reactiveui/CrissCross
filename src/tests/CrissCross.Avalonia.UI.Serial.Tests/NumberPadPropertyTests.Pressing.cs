// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using NativeButton = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NumberPad</c>.</summary>
public sealed partial class NumberPadPropertyTests
{
    /// <summary>Checks each press of a digit button is announced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NumberPressedEvent_IsRaisedForEachDigitPressed() =>
        await Assert.That(static () => Gen.Int[1, LargestDigit].Sample(
            static digit =>
            {
                NumberPad pad = new();
                using ControlHost host = new(pad);
                var heard = 0;
                pad.AddHandler(NumberPad.NumberPressedEvent, (_, _) => heard++);
                var name = $"PART_Button{digit}";
                foreach (var visual in pad.GetVisualDescendants())
                {
                    if (visual is NativeButton button && string.Equals(button.Name, name, StringComparison.Ordinal))
                    {
                        button.RaiseEvent(new(NativeButton.ClickEvent));
                    }
                }

                return heard == 1 && pad.Value.EndsWith(digit.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
