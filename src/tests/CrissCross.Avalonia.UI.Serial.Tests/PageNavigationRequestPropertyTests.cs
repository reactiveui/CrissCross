// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
#else
using CrissCross.Avalonia.UI;
#endif
using Border = Avalonia.Controls.Border;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>PageNavigationRequest</c>.</summary>
public sealed class PageNavigationRequestPropertyTests
{
    /// <summary>Checks a request names its page type and keeps its data context.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PageTypeAndDataContext_AreKept() =>
    await Assert.That(static () => Gen.String.Sample(static data =>
    {
        PageNavigationRequest<Border> request = new() { DataContext = data };
        return request.PageType == typeof(Border) && ReferenceEquals(request.DataContext, data)
            && new PageNavigationRequest<Border>().DataContext is null;
    })).ThrowsNothing();
}
