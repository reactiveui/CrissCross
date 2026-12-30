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

/// <summary>Tests for <c>ContentDialog</c>.</summary>
public sealed partial class ContentDialogPropertyTests
{
    /// <summary>Checks a title template set to none stays so.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TitleTemplate_IsKept() =>
        await Assert.That(static () => Gen.Bool.Sample(
            static opened =>
            {
                ContentDialog dialog = new() { TitleTemplate = null, IsVisible = opened };
                return dialog.TitleTemplate is null;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
