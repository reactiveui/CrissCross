// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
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

/// <summary>Properties of <see cref="AutoSuggestBoxQuerySubmittedEventArgs"/>.</summary>
public sealed class AutoSuggestBoxQuerySubmittedEventArgsPropertyTests
{
    /// <summary>The query and the source are reported as they were given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task QueryText_IsTheTextItWasGiven() =>
        await Assert.That(static () => Gen.String.Sample(static text =>
        {
            object source = new();
            AutoSuggestBoxQuerySubmittedEventArgs args = new(UIElement.LostFocusEvent, source) { QueryText = text };
            return args.QueryText == text && ReferenceEquals(args.Source, source) && args.RoutedEvent == UIElement.LostFocusEvent;
        })).ThrowsNothing();
}
