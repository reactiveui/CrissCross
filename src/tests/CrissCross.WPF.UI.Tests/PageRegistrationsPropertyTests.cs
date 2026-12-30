// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using CsCheck;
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

/// <summary>Properties of the page registrations.</summary>
public sealed class PageRegistrationsPropertyTests
{
    /// <summary>The latest registration wins, and receives the context of each navigation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Create_UsesTheLatestRegistration() =>
        await Assert.That(static () => Gen.Select(Gen.Int, Gen.Int, Gen.String, Drawn.Of).Sample(
            static (first, latest, context) =>
            {
                PageRegistrations.Register(_ => new NumberedPage(first, null));
                PageRegistrations.Register(given => new NumberedPage(latest, given));
                var page = (NumberedPage)PageRegistrations.Create(typeof(NumberedPage), context, null);
                _ = PageRegistrations.Unregister(typeof(NumberedPage));
                return page.Number == latest && ReferenceEquals(page.Context, context);
            },
            threads: 1)).ThrowsNothing();

    /// <summary>A page that records how it was made.</summary>
    /// <param name="number">The number of the registration.</param>
    /// <param name="context">The context given.</param>
    [DebuggerDisplay("NumberedPage: {Number}")]
    private sealed class NumberedPage(int number, object? context)
    {
        /// <summary>Gets the number of the registration.</summary>
        internal int Number { get; } = number;

        /// <summary>Gets the context given.</summary>
        internal object? Context { get; } = context;
    }
}
