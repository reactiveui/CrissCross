// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.DualPickerControlBase;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.DualPickerControlBase;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the reports of channel changes of <c>DualPickerControlBase</c>.</summary>
public sealed partial class DualPickerControlBasePropertyTests
{
    /// <summary>A change of the channels is reported to derived pickers, and setting the same colour again is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnComponentsChanged_ReportsEachNewColor() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ComponentProbe(),
            UiValues.AnyColor.Array[1, 6],
            static (picker, colors) =>
            {
                foreach (var color in colors)
                {
                    var changed = picker.SelectedColor != color;
                    var before = picker.Changes;
                    picker.SelectedColor = color;
                    var after = picker.Changes;
                    picker.SelectedColor = color;
                    if ((after > before) != changed || picker.Changes != after)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();

    /// <summary>Counts the reports.</summary>
    private sealed class ComponentProbe : Subject
    {
        /// <summary>Gets the number of reports.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnComponentsChanged()
        {
            Changes++;
            base.OnComponentsChanged();
        }
    }
}
