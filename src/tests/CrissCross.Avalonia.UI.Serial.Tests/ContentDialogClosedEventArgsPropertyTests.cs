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

/// <summary>Tests for <c>ContentDialogClosedEventArgs</c>.</summary>
public sealed class ContentDialogClosedEventArgsPropertyTests
{
    /// <summary>Checks the data keeps the result it was made with.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Result_IsTheOneItWasMadeWith() =>
        await Assert.That(static () => Gen.Enum<ContentDialogResult>().Sample(
            static result => new ContentDialogClosedEventArgs(result).Result == result,
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
