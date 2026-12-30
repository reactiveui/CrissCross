// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;
#else
namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Member properties of <c>CustomMessageBoxRequest</c>.</summary>
public sealed class CustomMessageBoxRequestPropertyTests
{
    /// <summary>The buttons start empty and keep the labels given, in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Buttons_KeepTheLabelsInOrder() =>
        await Assert.That(static () => Gen.String.Array[0, 8].Sample(static labels =>
        {
            CustomMessageBoxRequest request = new();
            var startsEmpty = request.Buttons.Count == 0;
            request.Buttons = labels;
            return startsEmpty && request.Buttons.SequenceEqual(labels);
        })).ThrowsNothing();
}
