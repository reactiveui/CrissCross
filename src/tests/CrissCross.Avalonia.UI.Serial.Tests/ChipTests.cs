// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the chip.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ChipTests
{
    /// <summary>Checks the content and state of a chip are kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContentAndState_AreKept()
    {
        var chip = new Chip { Icon = "icon", IsRemovable = true, IsSelected = true, Text = "chip" };

        await Assert.That(chip.Text).IsEqualTo("chip");
        await Assert.That(chip.Icon).IsEqualTo("icon");
        await Assert.That(chip.IsSelected).IsTrue();
        await Assert.That(chip.IsRemovable).IsTrue();
    }
}
