// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="WindowsSafeArray"/>.</summary>
public sealed class WindowsSafeArrayTests
{
    /// <summary>Checks only numbers of two types make arrays.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task VariantType_NamesTheTwoNumberTypes()
    {
        await Assert.That(WindowsSafeArray.VariantType<int>()).IsEqualTo(WindowsVariant.Int32);
        await Assert.That(WindowsSafeArray.VariantType<double>()).IsEqualTo(WindowsVariant.Double);
        await Assert.That(static () => WindowsSafeArray.VariantType<long>()).Throws<NotSupportedException>();
    }
}
