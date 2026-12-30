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

/// <summary>Tests for <c>RichTextHyperlinkEventArgs</c>.</summary>
public sealed class RichTextHyperlinkEventArgsPropertyTests
{
    /// <summary>Checks the data keeps the link, its target and whether it was handled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NavigationUriAndTargetAndHandled_AreKept() =>
        await Assert.That(static () => Gen.Select(Gen.String, Gen.String, Gen.Bool, Drawn.Of).Sample(
            static (uri, target, handled) =>
            {
                RichTextHyperlinkEventArgs args = new(uri, target) { Handled = handled };
                return args.NavigationUri == uri && args.Target == target && args.Handled == handled;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
