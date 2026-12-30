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

/// <summary>Tests for <c>ContentDialogButtonClickEventArgs</c>.</summary>
public sealed class ContentDialogButtonClickEventArgsPropertyTests
{
    /// <summary>Checks the data names the button it was made with.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Button_IsTheOneItWasMadeWith() =>
        await Assert.That(static () => Gen.Enum<ContentDialogButton>().Sample(
            static button => new ContentDialogButtonClickEventArgs(button).Button == button,
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
