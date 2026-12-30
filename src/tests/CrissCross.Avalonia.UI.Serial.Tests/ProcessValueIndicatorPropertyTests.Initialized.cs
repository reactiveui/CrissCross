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

/// <summary>Tests for <c>ProcessValueIndicator</c>.</summary>
public sealed partial class ProcessValueIndicatorPropertyTests
{
    /// <summary>Checks an indicator with no value shows an empty label once it is initialized.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnInitialized_ProjectsTheEmptyState() =>
        await Assert.That(static () => Gen.Int[1, Registration.Samples].Sample(
            static width =>
            {
                ProcessValueIndicator indicator = new() { Width = width };
                using ControlHost host = new(indicator);
                return indicator.IsInitialized && indicator.State is null && indicator.Label is not null;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
