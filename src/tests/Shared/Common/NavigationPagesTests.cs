// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="NavigationPages"/>.</summary>
public sealed class NavigationPagesTests
{
    /// <summary>Checks a kept page is made once, and a page that is not kept is made each time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Remember_MakesAKeptPageOnce()
    {
        Dictionary<Type, object> pages = [];

        var kept = NavigationPages.Remember(pages, typeof(string), true, static () => new());
        var again = NavigationPages.Remember(pages, typeof(string), true, static () => new());
        var fresh = NavigationPages.Remember(pages, typeof(string), false, static () => new());

        await Assert.That(again).IsSameReferenceAs(kept);
        await Assert.That(fresh).IsNotSameReferenceAs(kept);
    }

    /// <summary>Checks a page that could not be made is tried again on the next visit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Remember_AfterNoPage_MakesItAgain()
    {
        Dictionary<Type, object> pages = [];

        var missing = NavigationPages.Remember(pages, typeof(string), true, static () => null);
        var page = NavigationPages.Remember(pages, typeof(string), true, static () => "page");

        await Assert.That(missing).IsNull();
        await Assert.That(page).IsEqualTo("page");
    }

    /// <summary>Checks no type gives no page without asking the factory.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Remember_WithoutAType_GivesNothing()
    {
        var made = 0;

        var page = NavigationPages.Remember([], null, true, () => ++made);

        await Assert.That(page).IsNull();
        await Assert.That(made).IsEqualTo(0);
    }

    /// <summary>Checks a factory that fills the cache itself does not break it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Remember_WhenTheFactoryAsksAgain_KeepsTheOuterPage()
    {
        const string Outer = "outer";
        Dictionary<Type, object> pages = [];

        var page = NavigationPages.Remember(pages, typeof(string), true, () =>
        {
            _ = NavigationPages.Remember(pages, typeof(string), true, static () => "inner");
            return Outer;
        });

        await Assert.That(page).IsEqualTo(Outer);
        await Assert.That(pages[typeof(string)]).IsEqualTo(Outer);
    }
}
