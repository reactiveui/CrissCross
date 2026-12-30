// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the page registrations.</summary>
public sealed class PageRegistrationsTests
{
    /// <summary>A registered page is made afresh each time until it is removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Register_MakesANewPageEachTime()
    {
        PageRegistrations.Register(static _ => new System.Text.StringBuilder());

        var first = PageRegistrations.Create(typeof(System.Text.StringBuilder), null, null);
        var second = PageRegistrations.Create(typeof(System.Text.StringBuilder), null, null);
        var removed = PageRegistrations.Unregister(typeof(System.Text.StringBuilder));

        await Assert.That(first).IsTypeOf<System.Text.StringBuilder>();
        await Assert.That(second).IsNotSameReferenceAs(first);
        await Assert.That(removed).IsTrue();
        await Assert.That(PageRegistrations.Unregister(typeof(System.Text.StringBuilder))).IsFalse();
        await Assert.That(static () => PageRegistrations.Create(typeof(System.Text.StringBuilder), null, null)).Throws<InvalidOperationException>();
    }

    /// <summary>A missing factory or type is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Registrations_NeedTheirArguments()
    {
        await Assert.That(static () => PageRegistrations.Register<System.Text.StringBuilder>(null!)).Throws<ArgumentNullException>();
        await Assert.That(static () => PageRegistrations.Unregister(null!)).Throws<ArgumentNullException>();
    }
}
