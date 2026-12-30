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

/// <summary>Checks the members of <c>NavigatingCancelEventArgs</c>.</summary>
public sealed class NavigatingCancelEventArgsPropertyTests
{
    /// <summary>Verifies the event, source, page and cancel flag are kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_KeepsTheEventSourcePageAndCancel()
    {
        Gen.Select(Gen.String, Gen.String, Gen.Bool, Drawn.Of).Sample(static (source, page, cancel) =>
        {
            var args = new NavigatingCancelEventArgs(NavigationView.NavigatingEvent, source) { Page = page };
            var started = !args.Cancel;
            args.Cancel = cancel;
            return started && args.Cancel == cancel && args.RoutedEvent == NavigationView.NavigatingEvent
                && ReferenceEquals(args.Source, source) && ReferenceEquals(args.Page, page);
        });
        await Task.CompletedTask;
    }
}
