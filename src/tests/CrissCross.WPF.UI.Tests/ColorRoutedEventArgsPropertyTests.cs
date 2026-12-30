// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif
using Color = System.Windows.Media.Color;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of <see cref="ColorRoutedEventArgs"/>.</summary>
public sealed class ColorRoutedEventArgsPropertyTests
{
    /// <summary>The colour and the event are reported as they were given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Color_IsTheColorItWasGiven() =>
        await Assert.That(static () => Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Byte, Color.FromArgb).Sample(static color =>
        {
            ColorRoutedEventArgs args = new(UIElement.LostFocusEvent, color);
            return args.Color == color && args.RoutedEvent == UIElement.LostFocusEvent;
        })).ThrowsNothing();
}
