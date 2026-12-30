// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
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

/// <summary>Properties of <see cref="PageNavigationRegistration{TWindow, TPage}"/>.</summary>
public sealed class PageNavigationRegistrationPropertyTests
{
    /// <summary>Every registration of one pair names the same window and page types.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WindowTypeAndPageType_AreTheTypeArguments() =>
        await Assert.That(static () => Gen.Int[1, 4].Sample(static count =>
        {
            for (var i = 0; i < count; i++)
            {
                PageNavigationRegistration<Version, StringBuilder> registration = new();
                if (registration.WindowType != typeof(Version) || registration.PageType != typeof(StringBuilder))
                {
                    return false;
                }
            }

            return true;
        })).ThrowsNothing();
}
