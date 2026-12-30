// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using MessageBoxButton = CrissCross.Reactive.WinUI.UI.MessageBoxButton;
using StandardMessageBoxRequest = CrissCross.Reactive.WinUI.UI.StandardMessageBoxRequest;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using MessageBoxButton = CrissCross.WinUI.UI.MessageBoxButton;
using StandardMessageBoxRequest = CrissCross.WinUI.UI.StandardMessageBoxRequest;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the equality of <c>StandardMessageBoxRequest</c>.</summary>
public sealed class StandardMessageBoxRequestPropertyTests
{
    /// <summary>A request from a small set of values, so that equal ones are common.</summary>
    private static readonly Gen<StandardMessageBoxRequest> Request = Gen.Select(
        Gen.OneOf("a", "b", string.Empty),
        Gen.OneOf("a", "b"),
        Gen.Enum<MessageBoxButton>(),
        static (message, title, buttons) => new StandardMessageBoxRequest(message, title, buttons));

    /// <summary>Requests are equal exactly when their message, title and buttons are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MessageAndTitleAndButtons_DecideEquality() =>
        await Assert.That(static () => Gen.Select(Request, Request, static (first, second) => new RequestPair(first, second))
            .Sample(static pair => pair.First.Equals(pair.Second)
                == (pair.First.Message == pair.Second.Message && pair.First.Title == pair.Second.Title && pair.First.Buttons == pair.Second.Buttons)))
            .ThrowsNothing();

    /// <summary>Two requests to compare.</summary>
    /// <param name="First">The first.</param>
    /// <param name="Second">The second.</param>
    private readonly record struct RequestPair(StandardMessageBoxRequest First, StandardMessageBoxRequest Second);
}
