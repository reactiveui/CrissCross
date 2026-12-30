// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Interactivity;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Border = Avalonia.Controls.Border;
using Button = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NavigatingCancelEventArgs</c>.</summary>
public sealed class NavigatingCancelEventArgsPropertyTests
{
    /// <summary>Checks the data keeps the page it was made with.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PageAndCancel_AreKept() =>
        await Assert.That(static () => Gen.Select(Gen.String, Gen.Bool, Drawn.Of).Sample(
            static (page, flag) =>
            {
                NavigatingCancelEventArgs args = new(Button.ClickEvent, new Border()) { Page = page, Cancel = flag };
                return ReferenceEquals(args.Page, page) && args.Cancel == flag;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
