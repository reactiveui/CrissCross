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

/// <summary>Property tests for <see cref="WindowsSafeArrayUnknownMarshaller"/>.</summary>
public sealed class WindowsSafeArrayUnknownMarshallerPropertyTests
{
    /// <summary>The longest array of objects of a sample.</summary>
    private const int LongestObjectArray = 64;

    /// <summary>The number of times the same value is asked for when looking for a leak.</summary>
    private const int Repeats = 2000;

    /// <summary>Checks arrays of objects hand the same objects back and release every reference they took.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ObjectArrays_ReleaseEveryReference()
    {
        using var arrays = new FakeSafeArrays();
        var element = new object();
        var reference = WindowsVariant.Reference(element);
        var held = References(reference);

        Gen.Int[0, LongestObjectArray].Sample(
            length =>
            {
                var values = new object[length];
                Array.Fill(values, element);
                var array = WindowsSafeArrayUnknownMarshaller.ConvertToUnmanaged(values);
                var read = WindowsSafeArrayUnknownMarshaller.ConvertToManaged(array);
                WindowsSafeArrayUnknownMarshaller.Free(array);
                return read.Length == length
                    && Array.TrueForAll(read, item => ReferenceEquals(item, element))
                    && References(reference) == held
                    && arrays.Live == 0
                    && arrays.Locks == 0;
            },
            threads: 1);

        for (var i = 0; i < Repeats; i++)
        {
            var variant = WindowsVariant.From(element is null ? null : new[] { i }, arrays.Calls);
            WindowsVariant.Free(in variant, arrays.Calls);
        }

        await Assert.That(arrays.Live).IsEqualTo(0);
        await Assert.That(References(reference)).IsEqualTo(held);
        _ = Marshal.Release(reference);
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
