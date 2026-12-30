// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>PickerControlBase</c>.</summary>
public sealed class PickerControlBasePropertyTests
{
    /// <summary>Verifies raising the routed event calls the ColorChanged handlers until they are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorChanged_ReachesItsHandlers() =>
        await Assert.That(await UiProperty.Sample(
            static () => new PickerControlBase(),
            UiValues.Count,
            static (owner, times) =>
            {
                var calls = 0;
                EventHandler<RoutedEventArgs> handler = (_, _) => calls++;
                owner.ColorChanged += handler;
                for (var i = 0; i < times; i++)
                {
                    owner.RaiseEvent(new(PickerControlBase.ColorChangedEvent));
                }

                owner.ColorChanged -= handler;
                owner.RaiseEvent(new(PickerControlBase.ColorChangedEvent));
                return calls == times;
            })).IsTrue();

    /// <summary>Verifies initializing gives the picker its color channels, and doing it again keeps them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnInitialized_MakesTheColorChannelsOnce() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbePicker(),
            Gen.Int[1, 4],
            static (picker, times) =>
            {
                picker.ExposedInitialize();
                var first = picker.Color;
                for (var i = 0; i < times; i++)
                {
                    picker.ExposedInitialize();
                }

                return first is not null && ReferenceEquals(picker.Color, first);
            })).IsTrue();

    /// <summary>A picker that lets the tests reach its initialization.</summary>
    [DebuggerDisplay("ProbePicker")]
    private sealed class ProbePicker : PickerControlBase
    {
        /// <summary>Runs the initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void ExposedInitialize() => OnInitialized(EventArgs.Empty);
    }
}
