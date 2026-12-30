// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using NumberBox = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NumberBox = CrissCross.WinUI.UI.Controls.NumberBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a value that goes past a limit.</summary>
public sealed partial class NumberBoxTests
{
    /// <summary>A value past the limit that the box already shows changes nothing and reports nothing.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Value_PastTheLimitItAlreadyHas_ReportsNoChange()
    {
        const double Highest = 5D;
        const double Past = 9D;
        var box = new NumberBox { Maximum = Highest, Value = Highest };
        var changes = 0;
        box.ValueChanged += (_, _) => changes++;
        var seen = string.Empty;

        await TestWindow.Show(box, () =>
        {
            box.Value = Past;
            seen = $"{box.Value} {changes}";
        });

        await Assert.That(seen).IsEqualTo($"{Highest} 0");
    }
}
