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
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of <see cref="PageNavigationRequest{TPage}"/>.</summary>
public sealed class PageNavigationRequestPropertyTests
{
    /// <summary>Every request names its type argument as the page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PageType_IsTheTypeArgument() =>
        await Assert.That(static () => Gen.Bool.Sample(static isText =>
            isText
                ? new PageNavigationRequest<string>().PageType == typeof(string)
                : new PageNavigationRequest<Version>().PageType == typeof(Version))).ThrowsNothing();
}
