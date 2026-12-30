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
    /// <summary>The longest array of a sample.</summary>
    private const int LongestArray = 4096;

    /// <summary>Checks every value the provider hands out comes back equal, and freeing it leaves no array behind.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Values_SurviveTheRoundTripAndLeaveNothingBehind()
    {
        using var arrays = new FakeSafeArrays();
        var values = Gen.OneOf(
            Gen.Const((object)null!),
            Gen.Bool.Select(static value => (object)value),
            Gen.Int.Select(static value => (object)value),
            Gen.Double.Select(static value => (object)value),
            Gen.String.Select(static value => (object)value),
            Gen.Int.Array[0, LongestArray].Select(static value => (object)value),
            Gen.Double.Array[0, LongestArray].Select(static value => (object)value));

        values.Sample(
            value =>
            {
                var variant = WindowsVariant.From(value, arrays.Calls);
                var read = WindowsVariant.ToObject(in variant, arrays.Calls);
                WindowsVariant.Free(in variant, arrays.Calls);
                return Same(value, read) && arrays.Live == 0 && arrays.Locks == 0;
            },
            threads: 1);

        await Assert.That(Same(Array.Empty<int>(), Array.Empty<int>())).IsTrue();
    }

    /// <summary>Checks a number of a less common type keeps its type and its value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OtherNumbers_KeepTheirTypeAndValue()
    {
        using var arrays = new FakeSafeArrays();
        Gen.OneOf(
            Gen.Float.Select(static value => (object)value),
            Gen.Long.Select(static value => (object)value),
            Gen.Short.Select(static value => (object)value),
            Gen.Byte.Select(static value => (object)value),
            Gen.UInt.Select(static value => (object)value))
            .Sample(
                value =>
                {
                    var variant = WindowsVariant.From(value, arrays.Calls);
                    return value.Equals(WindowsVariant.ToObject(in variant, arrays.Calls));
                },
                threads: 1);

        Gen.Long.Sample(
            bits =>
                Read(WindowsVariant.SByte, bits, arrays).Equals((sbyte)bits)
                && Read(WindowsVariant.UInt16, bits, arrays).Equals((ushort)bits)
                && Read(WindowsVariant.UInt64, bits, arrays).Equals(unchecked((ulong)(IntPtr.Size == sizeof(long) ? bits : (uint)bits))),
            threads: 1);

        await Assert.That(Read(WindowsVariant.Null, 0, arrays) is null).IsTrue();
        await Assert.That(WindowsVariant.From(WindowsTextUnit.Word, arrays.Calls).Type).IsEqualTo(WindowsVariant.Int32);
        await Assert.That(WindowsVariant.From(new Version(), arrays.Calls).Type).IsEqualTo(WindowsVariant.Empty);
        await Assert.That(WindowsVariant.From(true, arrays.Calls).Bits & ushort.MaxValue).IsEqualTo(ushort.MaxValue);
        await Assert.That(() => Read(ushort.MaxValue >> 4, 0, arrays)).Throws<ArgumentException>();
        await Assert.That(Read(WindowsVariant.Text, 0, arrays).Equals(string.Empty)).IsTrue();
    }

    /// <summary>Checks a type the provider does not read is refused, arrays of such a type included.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnsupportedTypes_AreRefused()
    {
        using var arrays = new FakeSafeArrays();

        // The type codes of the Windows SDK that are read: empty, null, the numbers, text, truth, objects and three arrays.
        int[] supported = [0, 1, 2, 3, 4, 5, 8, 11, 13, 16, 17, 18, 19, 20, 21, 0x2003, 0x2005, 0x200D];

        Gen.OneOf(Gen.Int[0, byte.MaxValue], Gen.Int[0x2000, 0x2100], Gen.Int[0, ushort.MaxValue]).Sample(
            type =>
            {
                if (Array.IndexOf(supported, type) >= 0)
                {
                    return true;
                }

                try
                {
                    _ = Read(type, 0, arrays);
                    return false;
                }
                catch (ArgumentException)
                {
                    return true;
                }
            },
            threads: 1);

        // Every other code too, so that no neighbour of a supported one is left to chance.
        var accepted = new List<int>();
        for (var type = 0; type <= ushort.MaxValue; type++)
        {
            if (Array.IndexOf(supported, type) >= 0)
            {
                continue;
            }

            try
            {
                _ = Read(type, 0, arrays);
                accepted.Add(type);
            }
            catch (ArgumentException)
            {
                // Refused, as it should be.
            }
        }

        await Assert.That(accepted).IsEmpty();
    }

    /// <summary>Compares a value with what came back.</summary>
    /// <param name="expected">The value.</param>
    /// <param name="actual">What came back.</param>
    /// <returns><see langword="true"/> when they are the same.</returns>
    private static bool Same(object? expected, object? actual) => expected switch
    {
        int[] numbers => actual is int[] read && numbers.AsSpan().SequenceEqual(read),
        double[] numbers => actual is double[] read && numbers.AsSpan().SequenceEqual(read),
        _ => Equals(expected, actual),
    };

    /// <summary>Reads a variant made from its type and bits.</summary>
    /// <param name="type">The type.</param>
    /// <param name="bits">The value bits.</param>
    /// <param name="arrays">The array functions.</param>
    /// <returns>The value.</returns>
    private static object Read(int type, long bits, FakeSafeArrays arrays)
    {
        var variant = new WindowsAutomationVariant((ushort)type, 0, 0, 0, unchecked((nint)bits), 0);
        return WindowsVariant.ToObject(in variant, arrays.Calls)!;
    }
}
