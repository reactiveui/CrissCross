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

/// <summary>Properties of <see cref="ContentDialogClosingEventArgs"/>.</summary>
public sealed class ContentDialogClosingEventArgsPropertyTests
{
    /// <summary>A handler's cancel choice is kept, and the result stays as it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Cancel_KeepsTheLastValueAndLeavesTheResult() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<ContentDialogResult>(), Gen.Bool.Array[1, 6], Drawn.Of).Sample(static (result, choices) =>
        {
            ContentDialogClosingEventArgs args = new(UIElement.LostFocusEvent, new()) { Result = result };
            var startsOpen = !args.Cancel;
            foreach (var choice in choices)
            {
                args.Cancel = choice;
            }

            return startsOpen && args.Cancel == choices[^1] && args.Result == result;
        })).ThrowsNothing();
}
