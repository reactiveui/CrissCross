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

/// <summary>Properties of <see cref="BreadcrumbBarItemClickedEventArgs"/>.</summary>
public sealed class BreadcrumbBarItemClickedEventArgsPropertyTests
{
    /// <summary>The clicked item and its place are reported as they were given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemAndIndex_AreWhatItWasGiven() =>
        await Assert.That(static () => Gen.Select(Gen.String, Gen.Int, Drawn.Of).Sample(static (text, index) =>
        {
            BreadcrumbBarItemClickedEventArgs args = new(UIElement.LostFocusEvent, new(), text, index);
            return ReferenceEquals(args.Item, text) && args.Index == index;
        })).ThrowsNothing();
}
