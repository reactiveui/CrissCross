// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks chip model projection.</summary>
public sealed partial class ChipTests
{
    /// <summary>Verifies removing the model keeps the text already shown.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Chip_NullModel_KeepsText()
    {
        var chip = new Chip { Model = new("id", "Chip") };

        chip.Model = null;

        await Assert.That(chip.Text).IsEqualTo("Chip");
    }
}
