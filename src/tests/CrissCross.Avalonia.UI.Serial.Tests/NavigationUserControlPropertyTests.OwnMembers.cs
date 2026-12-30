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
    /// <summary>Checks whether going back is possible is only known once the control is shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task CanNavigateBack_IsGivenOnceShown() =>
        await Assert.That(static () => Gen.Int[0, Registration.Greatest].Sample(
            static number =>
            {
                Library control = new() { Name = $"owned{number}" };
                var before = control.CanNavigateBack;
                using ControlHost host = new(control);
                return before is null && control.CanNavigateBack is not null;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
