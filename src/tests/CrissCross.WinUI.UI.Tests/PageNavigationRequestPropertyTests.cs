// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using PageNavigationRequest = CrissCross.Reactive.WinUI.UI.PageNavigationRequest<Microsoft.UI.Xaml.Controls.Grid>;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using PageNavigationRequest = CrissCross.WinUI.UI.PageNavigationRequest<Microsoft.UI.Xaml.Controls.Grid>;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>PageNavigationRequest</c>.</summary>
public sealed class PageNavigationRequestPropertyTests
{
    /// <summary>A request names the page of its type argument.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PageType_IsTheTypeArgument() =>
        await Assert.That(static () => Gen.Int[1, 3].Sample(static _ => new PageNavigationRequest().PageType == typeof(Microsoft.UI.Xaml.Controls.Grid)))
            .ThrowsNothing();
}
