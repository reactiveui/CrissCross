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

/// <summary>Checks the members of <c>ThumbRate</c>.</summary>
public sealed partial class ThumbRatePropertyTests
{
    /// <summary>Verifies pressing a thumb chooses it, and pressing the chosen thumb clears the rating.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateButtonCommand_TogglesTheRating() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ThumbRate(),
            Gen.Select(Gen.Enum<ThumbRateState>(), Gen.Enum<ThumbRateState>(), Drawn.Of),
            static (owner, states) =>
            {
                var (before, pressed) = states;
                owner.State = before;
                ((System.Windows.Input.ICommand)owner.TemplateButtonCommand).Execute(pressed);
                return owner.State == (before == pressed ? ThumbRateState.None : pressed);
            })).IsTrue();

    /// <summary>Verifies raising the routed event calls the StateChanged handlers until they are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StateChanged_ReachesItsHandlers() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ThumbRate(),
            UiValues.Count,
            static (owner, times) =>
            {
                var calls = 0;
                EventHandler<RoutedEventArgs> handler = (_, _) => calls++;
                owner.StateChanged += handler;
                for (var i = 0; i < times; i++)
                {
                    owner.RaiseEvent(new(ThumbRate.StateChangedEvent));
                }

                owner.StateChanged -= handler;
                owner.RaiseEvent(new(ThumbRate.StateChangedEvent));
                return calls == times;
            })).IsTrue();
}
