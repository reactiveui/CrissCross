// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif
using NativeButtons = System.Windows.MessageBoxButton;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of <see cref="StandardMessageBoxRequest"/>.</summary>
public sealed class StandardMessageBoxRequestPropertyTests
{
    /// <summary>The message, title and buttons are reported as they were given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Members_AreWhatTheyWereGiven() =>
        await Assert.That(static () => Gen.Select(Gen.String, Gen.String, Gen.Enum<NativeButtons>(), Drawn.Of).Sample(static (message, title, buttons) =>
        {
            StandardMessageBoxRequest request = new(message, title, buttons);
            return request.Message == message && request.Title == title && request.Buttons == buttons;
        })).ThrowsNothing();
}
