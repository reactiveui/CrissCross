// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using TextBlock = Avalonia.Controls.TextBlock;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NavigationView</c>.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>Checks a page asked for again while it is being shown is recorded twice, and going back still moves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task GoBack_MovesThroughAPageRecordedTwice() =>
        await Assert.That(static () => Gen.Int[1, MostSteps].Sample(
            static number =>
            {
                NavigationView view = new();
                var page = typeof(TextBlock);
                _ = view.MenuItems.Add(new NavigationViewItem($"home{number}", page, static () => new TextBlock()));
                var again = false;
                view.Navigated += (_, _) =>
                {
                    if (again)
                    {
                        return;
                    }

                    again = true;
                    _ = view.Navigate(page);
                };

                return view.Navigate(page) && view.CanGoBack && view.GoBack() && !view.CanGoBack;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
