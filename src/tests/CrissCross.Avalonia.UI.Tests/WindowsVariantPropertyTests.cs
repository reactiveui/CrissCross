// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks values survive the trip into the VARIANT and SAFEARRAY forms of UI Automation and leave nothing behind.</summary>
public sealed class WindowsVariantPropertyTests
{
    /// <summary>Where a 32-bit array descriptor puts its element count.</summary>
    private const int CountOffset32 = 16;

    /// <summary>Where a 64-bit array descriptor puts its element count.</summary>
    private const int CountOffset64 = 24;

    /// <summary>Checks a system without these arrays refuses to use them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Unavailable_RefusesEveryFunction()
    {
        var calls = WindowsSafeArrayCalls.Unavailable;

        await Assert.That(() => calls.Create(WindowsVariant.Int32, 1)).Throws<PlatformNotSupportedException>();
        await Assert.That(() => calls.Lock(1)).Throws<PlatformNotSupportedException>();
        await Assert.That(() => calls.Unlock(1)).Throws<PlatformNotSupportedException>();
        await Assert.That(() => calls.Free(1, WindowsVariant.Int32)).Throws<PlatformNotSupportedException>();
    }

    /// <summary>Checks a 64-bit value survives both layouts, and the element count is where each layout puts it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Layouts_OfBothPointerSizesHoldAWholeValue()
    {
        Gen.Long.Sample(
            static bits =>
                WindowsAutomationVariant.ReadBits(unchecked((nint)(int)bits), WindowsVariant.HighPart(bits, sizeof(int)), sizeof(int)) == bits
                && WindowsVariant.HighPart(bits, sizeof(long)) == 0
                && WindowsAutomationVariant.ReadBits(unchecked((nint)bits), 0, sizeof(long)) == unchecked((nint)bits),
            threads: 1);

        // A SAFEARRAY descriptor puts the count after two shorts, two integers and one pointer.
        await Assert.That(WindowsSafeArray.CountOffsetFor(sizeof(int))).IsEqualTo(CountOffset32);
        await Assert.That(WindowsSafeArray.CountOffsetFor(sizeof(long))).IsEqualTo(CountOffset64);
    }
}
