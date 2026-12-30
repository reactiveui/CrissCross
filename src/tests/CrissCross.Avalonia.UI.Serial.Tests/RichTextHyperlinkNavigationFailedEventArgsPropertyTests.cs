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

/// <summary>Tests for <c>RichTextHyperlinkNavigationFailedEventArgs</c>.</summary>
public sealed class RichTextHyperlinkNavigationFailedEventArgsPropertyTests
{
    /// <summary>Checks the data keeps the link and why it failed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NavigationUriAndMessage_AreKept() =>
        await Assert.That(static () => Gen.Select(Gen.String, Gen.String, Drawn.Of).Sample(
            static (uri, message) =>
            {
                RichTextHyperlinkNavigationFailedEventArgs args = new(uri, message);
                return args.NavigationUri == uri && args.Message == message;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
