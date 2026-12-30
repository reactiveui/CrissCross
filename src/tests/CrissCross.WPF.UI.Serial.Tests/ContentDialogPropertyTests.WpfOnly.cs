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

/// <summary>Checks the members of <c>ContentDialog</c>.</summary>
public sealed partial class ContentDialogPropertyTests
{
    /// <summary>Verifies DialogWidth keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DialogWidth_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.DialogWidthProperty,
            UiValues.Number,
            static (owner, value) => owner.DialogWidth = value,
            static owner => owner.DialogWidth)).IsTrue();

    /// <summary>Verifies DialogHeight keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DialogHeight_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.DialogHeightProperty,
            UiValues.Number,
            static (owner, value) => owner.DialogHeight = value,
            static owner => owner.DialogHeight)).IsTrue();

    /// <summary>Verifies DefaultButton keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultButton_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ContentDialog(),
            ContentDialog.DefaultButtonProperty,
            Gen.Enum<ContentDialogButton>(),
            static (owner, value) => owner.DefaultButton = value,
            static owner => owner.DefaultButton)).IsTrue();

    /// <summary>Verifies raising the routed event calls the Opened handlers until they are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Opened_ReachesItsHandlers() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ContentDialog(),
            UiValues.Count,
            static (owner, times) =>
            {
                var calls = 0;
                EventHandler<RoutedEventArgs> handler = (_, _) => calls++;
                owner.Opened += handler;
                for (var i = 0; i < times; i++)
                {
                    owner.RaiseEvent(new(ContentDialog.OpenedEvent));
                }

                owner.Opened -= handler;
                owner.RaiseEvent(new(ContentDialog.OpenedEvent));
                return calls == times;
            })).IsTrue();
}
