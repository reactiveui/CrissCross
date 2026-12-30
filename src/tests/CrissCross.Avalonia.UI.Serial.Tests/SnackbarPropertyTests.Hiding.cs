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

/// <summary>Tests for <c>Snackbar</c>.</summary>
public sealed partial class SnackbarPropertyTests
{
    /// <summary>Checks a snackbar with no presenter has nothing to wait for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task HideAsync_EndsAtOnceWithoutAPresenter() =>
        await Assert.That(static () => Gen.Bool.Sample(
            static shown => new Snackbar { IsShown = shown }.HideAsync().IsCompletedSuccessfully,
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
