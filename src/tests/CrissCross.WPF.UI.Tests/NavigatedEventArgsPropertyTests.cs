// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Checks the members of <c>NavigatedEventArgs</c>.</summary>
public sealed class NavigatedEventArgsPropertyTests
{
    /// <summary>Verifies the event, source and page are kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_KeepsTheEventSourceAndPage()
    {
        Gen.Select(Gen.String, Gen.String, Drawn.Of).Sample(static (source, page) =>
        {
            var args = new NavigatedEventArgs(NavigationView.NavigatedEvent, source) { Page = page };
            return args.RoutedEvent == NavigationView.NavigatedEvent && ReferenceEquals(args.Source, source) && ReferenceEquals(args.Page, page);
        });
        await Task.CompletedTask;
    }
}
