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

/// <summary>Properties of <see cref="ContentDialogClosedEventArgs"/>.</summary>
public sealed class ContentDialogClosedEventArgsPropertyTests
{
    /// <summary>The result is reported as it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Result_IsTheResultItWasGiven() =>
        await Assert.That(static () => Gen.Enum<ContentDialogResult>().Sample(static result =>
        {
            ContentDialogClosedEventArgs args = new(UIElement.LostFocusEvent, new()) { Result = result };
            return args.Result == result;
        })).ThrowsNothing();
}
