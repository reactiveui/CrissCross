// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of <see cref="AnimationCompletedEventArgs"/>.</summary>
public sealed class AnimationCompletedEventArgsPropertyTests
{
    /// <summary>Verifies the source is the argument and the event starts unhandled, then keeps the handled setting.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Members_KeepTheirValues() =>
        await Assert.That(await UiProperty.Sample(
            static () => 0,
            UiValues.Content,
            static (_, value) =>
            {
                var made = new AnimationCompletedEventArgs(value);
                var startsUnhandled = !made.Handled;
                made.Handled = true;
                return startsUnhandled && made.Handled && Equals(made.Source, value);
            })).IsTrue();
}
