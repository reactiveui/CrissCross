// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="WindowsSafeArray"/>.</summary>
public sealed class WindowsSafeArrayTests
{
    /// <summary>Checks a failure part way through making an array frees the array and what it already holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FailedArrays_AreFreed()
    {
        using var arrays = new FakeSafeArrays();
        var good = new object();
        var reference = WindowsVariant.Reference(good);
        var held = References(reference);

        arrays.FailNextUnlock = true;
        int[] numbers = [1];
        object[] objects = [good];
        await Assert.That(() => WindowsSafeArray.FromValues(numbers, arrays.Calls)).Throws<InvalidOperationException>();
        arrays.FailNextUnlock = true;
        await Assert.That(() => WindowsSafeArray.FromObjects(objects, arrays.Calls)).Throws<InvalidOperationException>();

        await Assert.That(References(reference)).IsEqualTo(held);
        _ = Marshal.Release(reference);

        // Filling fails while the array is locked, so it is unlocked and then freed.
        arrays.EmptyNextLock = true;
        await Assert.That(() => WindowsSafeArray.FromObjects(objects, arrays.Calls)).Throws<NullReferenceException>();

        await Assert.That(arrays.Live).IsEqualTo(0);
        await Assert.That(arrays.Locks).IsEqualTo(0);
    }

    /// <summary>Gets the number of references to an object.</summary>
    /// <param name="reference">A reference to it.</param>
    /// <returns>The number.</returns>
    private static int References(nint reference)
    {
        _ = Marshal.AddRef(reference);
        return Marshal.Release(reference);
    }
}
