// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>RatingControl</c>.</summary>
public sealed partial class RatingControlPropertyTests
{
    /// <summary>Verifies raising the routed event calls the ValueChanged handlers until they are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ValueChanged_ReachesItsHandlers() =>
        await Assert.That(await UiProperty.Sample(
            static () => new RatingControl(),
            UiValues.Count,
            static (owner, times) =>
            {
                var calls = 0;
                EventHandler<RoutedEventArgs> handler = (_, _) => calls++;
                owner.ValueChanged += handler;
                for (var i = 0; i < times; i++)
                {
                    owner.RaiseEvent(new(RatingControl.ValueChangedEvent));
                }

                owner.ValueChanged -= handler;
                owner.RaiseEvent(new(RatingControl.ValueChangedEvent));
                return calls == times;
            })).IsTrue();
}
