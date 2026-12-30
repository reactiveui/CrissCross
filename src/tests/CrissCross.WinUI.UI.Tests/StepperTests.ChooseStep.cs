// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>Stepper</c>.</summary>
public sealed partial class StepperTests
{
    /// <summary>A key that names no step stores nothing.</summary>
    /// <param name="key">The requested key.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null)]
    [Arguments("  ")]
    [Arguments("unknown")]
    public async Task ChooseStep_WithoutAnAvailableStep_StoresNothing(string? key)
    {
        var stored = 0;
        Stepper.ChooseStep(new(), key, (_, _, _) => stored++);
        await Assert.That(stored).IsEqualTo(0);
    }
}
