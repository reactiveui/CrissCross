// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextPartsPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextSystemClipboard</c>.</summary>
public sealed class RichTextSystemClipboardPropertyTests
{
    /// <summary>Checks the clipboard reader and writer do nothing without a clipboard.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Clipboard_IsOptional()
    {
        Gen.String.Sample(
            static text => RichTextSystemClipboard.WriteAsync(null, text, text, ControlResourceLimits.Default).IsCompletedSuccessfully,
            iter: Samples,
            threads: 1);

        await Assert.That(RichTextSystemClipboard.IsAvailable(null)).IsFalse();
        await Assert.That((await RichTextSystemClipboard.ReadAsync(null)).Equals(default)).IsTrue();
    }
}
