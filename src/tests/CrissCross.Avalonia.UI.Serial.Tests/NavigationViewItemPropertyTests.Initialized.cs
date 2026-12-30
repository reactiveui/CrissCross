// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NavigationViewItem</c>.</summary>
public sealed partial class NavigationViewItemPropertyTests
{
    /// <summary>The longest content tried.</summary>
    private const int MostLetters = 6;

    /// <summary>Checks an initialized item takes its page tag from its content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnInitialized_TakesTheTagFromTheContent() =>
        await Assert.That(static () => Gen.String[Gen.Char['a', 'z'], 1, MostLetters].Sample(
            static word =>
            {
                NavigationViewItem item = new() { Content = word };
                using ControlHost host = new(item);
                return word.AsSpan().SequenceEqual(item.TargetPageTag);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
