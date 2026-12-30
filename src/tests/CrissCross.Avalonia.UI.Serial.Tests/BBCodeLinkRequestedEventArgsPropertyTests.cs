// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>BBCodeLinkRequestedEventArgs</c>.</summary>
public sealed class BBCodeLinkRequestedEventArgsPropertyTests
{
    /// <summary>Checks the data keeps its address and refuses none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Uri_IsTheAddressItWasMadeWith()
    {
        Gen.Int.Sample(static page =>
    {
            var address = new Uri($"https://example.com/{page}");
            return new BBCodeLinkRequestedEventArgs(address).Uri == address;
        });

        await Assert.That(static () => new BBCodeLinkRequestedEventArgs(null!)).Throws<ArgumentNullException>();
    }
}
