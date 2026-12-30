// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using static CrissCross.Avalonia.UI.Tests.ValueTypesPropertyFixtures;
using Border = Avalonia.Controls.Border;
using Button = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ControlResourceLimits</c>.</summary>
public sealed partial class ControlResourceLimitsPropertyTests
{
    /// <summary>Checks the limits have their documented defaults, and compare by every value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Limits_HaveTheirDocumentedDefaultsAndCompareByValue()
    {
        Gen.Select(Gen.Int[0, Defaults().Length - 1], Gen.Int[1, ValueTypesPropertyFixtures.Largest], Drawn.Of).Sample(
            static (index, value) =>
            {
                var row = Defaults()[index];
                ControlResourceLimits limits = new();
                var changed = row.Change(limits, value);
                var again = row.Change(limits with { }, value);
                var isDefault = row.Read(limits) == row.Default && row.Read(changed) == value;
                var isEqual = changed == again && changed.Equals(again) && changed.Equals((object)again) && changed.GetHashCode() == again.GetHashCode();
                var isDifferent = value == row.Default || (changed != limits && !changed.Equals(limits) && !changed.Equals((object?)null));
                var text = changed!.ToString();
                return isDefault && isEqual && isDifferent && text.Contains($"{row.Name} = {value}", StringComparison.Ordinal);
            },
            threads: 1);

        await Assert.That(ControlResourceLimits.Default).IsEqualTo(new());
    }
}
