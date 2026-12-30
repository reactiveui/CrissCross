// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Markup;
using NativeBar = Microsoft.UI.Xaml.Controls.Primitives.ScrollBar;
using NativeTemplate = Microsoft.UI.Xaml.Controls.ControlTemplate;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.DynamicScrollBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.DynamicScrollBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the range that <c>DynamicScrollBar</c> gives its part.</summary>
public sealed partial class DynamicScrollBarPropertyTests
{
    /// <summary>A template with only the scroll bar part.</summary>
    private const string BarTemplate =
        """
        <ControlTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                         xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
          <ScrollBar x:Name="PART_ScrollBar" />
        </ControlTemplate>
        """;

    /// <summary>The step that moves the control.</summary>
    private const int MoveControl = 2;

    /// <summary>The part has the range of the control after every change, and a move of the part moves the control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnMinimumChangedAndOnMaximumChangedAndOnValueChanged_KeepThePartInStep()
    {
        var changes = Gen.Select(Gen.Int[0, 3], Gen.Int[0, 100], static (kind, amount) => new KindAndAmount(kind, amount)).Array[1, 10];
        await Assert.That(await ShownSamples.Sample(
            changes,
            static (panel, sequence) =>
            {
                var control = new Subject { Template = (NativeTemplate)XamlReader.Load(BarTemplate) };
                _ = ShownSamples.Place(panel, control);
                var part = ShownSamples.Descendant<NativeBar>(control)!;
                foreach (var (kind, amount) in sequence)
                {
                    switch (kind)
                    {
                        case 0:
                        {
                            control.Minimum = amount;
                            break;
                        }

                        case 1:
                        {
                            control.Maximum = amount;
                            break;
                        }

                        case MoveControl:
                        {
                            control.Value = amount;
                            break;
                        }

                        default:
                        {
                            part.Value = amount;
                            break;
                        }
                    }

                    if (!DoubleComparison.AreClose(part.Minimum, control.Minimum)
                        || !DoubleComparison.AreClose(part.Maximum, control.Maximum)
                        || !DoubleComparison.AreClose(part.Value, control.Value))
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
    }

    /// <summary>One change of the range.</summary>
    /// <param name="Kind">What is changed.</param>
    /// <param name="Amount">The new value.</param>
    private readonly record struct KindAndAmount(int Kind, int Amount);
}
