// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextWindowsAutomationUnavailableEventArgs</c>.</summary>
public sealed class RichTextWindowsAutomationUnavailableEventArgsPropertyTests
{
    /// <summary>Checks the data names the window and gives a reason.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task WindowAndReason_DescribeTheFailure() =>
        await Assert.That(static () => Gen.Int[0, Registration.Greatest].Sample(
            static number =>
            {
                Window window = new() { Title = $"{number}" };
                RichTextWindowsAutomationUnavailableEventArgs args = new(window);
                return ReferenceEquals(args.Window, window) && args.Reason.Length > 0;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
