// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="WindowsVariant"/>.</summary>
public sealed class WindowsVariantTests
{
    /// <summary>A number that is carried as it is.</summary>
    private const int Number = 42;

    /// <summary>Checks a value without a form of its own is empty, as no value is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task From_NothingOrAnUnknownType_IsEmpty()
    {
        var calls = WindowsSafeArrayCalls.Unavailable;

        await Assert.That(WindowsVariant.From(null, calls).Type).IsEqualTo(WindowsVariant.Empty);
        await Assert.That(WindowsVariant.From(new Version(), calls).Type).IsEqualTo(WindowsVariant.Empty);
    }

    /// <summary>Checks a number and a text come back as they went.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToObject_ReadsBackNumbersAndText()
    {
        var calls = WindowsSafeArrayCalls.Unavailable;
        var number = WindowsVariant.From(Number, calls);
        var text = WindowsVariant.From("words", calls);
        var read = WindowsVariant.ToObject(in text, calls);
        WindowsVariant.Free(in text, calls);

        await Assert.That(number.Type).IsEqualTo(WindowsVariant.Int32);
        await Assert.That(WindowsVariant.ToObject(in number, calls)).IsEqualTo(Number);
        await Assert.That(read).IsEqualTo("words");
    }
}
