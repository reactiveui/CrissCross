// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using Library = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
#else
using Library = CrissCross.Avalonia.UI.Controls.NavigationUserControl;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NavigationUserControl</c>.</summary>
public sealed partial class NavigationUserControlPropertyTests
{
    /// <summary>Checks a shown control has its navigation frame.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnInitializedAndOnAttachedToVisualTree_MakeTheFrame() =>
        await Assert.That(static () => Gen.Bool.Sample(
            static back =>
            {
                Library control = new() { NavigateBackIsEnabled = back };
                using ControlHost host = new(control);
                return control.NavigationFrame is not null;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
