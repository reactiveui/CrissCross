// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks that <see cref="Stepper"/> stores values only through the delegate it is given.</summary>
public sealed class StepperTests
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
        await Assert.That(stored == 0).IsTrue();
    }
}
