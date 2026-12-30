// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>Makes, reads and frees the VARIANT values of UI Automation.</summary>
internal static class WindowsVariant
{
    /// <summary>No value.</summary>
    internal const ushort Empty = 0;

    /// <summary>A database null.</summary>
    internal const ushort Null = 1;

    /// <summary>A 16-bit whole number.</summary>
    internal const ushort Int16 = 2;

    /// <summary>A 32-bit whole number.</summary>
    internal const ushort Int32 = 3;

    /// <summary>A 32-bit floating point number.</summary>
    internal const ushort Single = 4;

    /// <summary>A 64-bit floating point number.</summary>
    internal const ushort Double = 5;

    /// <summary>A text (BSTR).</summary>
    internal const ushort Text = 8;

    /// <summary>A truth value: -1 or 0.</summary>
    internal const ushort Boolean = 11;

    /// <summary>A COM object.</summary>
    internal const ushort Unknown = 13;

    /// <summary>A signed byte.</summary>
    internal const ushort SByte = 16;

    /// <summary>A byte.</summary>
    internal const ushort Byte = 17;

    /// <summary>An unsigned 16-bit whole number.</summary>
    internal const ushort UInt16 = 18;

    /// <summary>An unsigned 32-bit whole number.</summary>
    internal const ushort UInt32 = 19;

    /// <summary>A 64-bit whole number.</summary>
    internal const ushort Int64 = 20;

    /// <summary>An unsigned 64-bit whole number.</summary>
    internal const ushort UInt64 = 21;

    /// <summary>The flag of an array of another type.</summary>
    internal const ushort Array = 0x2000;

    /// <summary>The number of bits in half a 64-bit value.</summary>
    private const int HalfBits = 32;

    /// <summary>Makes a variant holding an array.</summary>
    /// <param name="array">The array.</param>
    /// <param name="elementType">The variant type of its elements.</param>
    /// <returns>The variant, which now owns the array.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static WindowsAutomationVariant OfArray(nint array, ushort elementType) => Create((ushort)(Array | elementType), array);

    /// <summary>Makes a variant from a value.</summary>
    /// <param name="value">The value.</param>
    /// <param name="calls">The array functions.</param>
    /// <returns>The variant, owned by the caller. A value UI Automation has no type for gives an empty variant.</returns>
    internal static WindowsAutomationVariant From(object? value, in WindowsSafeArrayCalls calls) => value switch
    {
        null => default,
        bool truth => Create(Boolean, truth ? ushort.MaxValue : 0),
        int number => Create(Int32, (uint)number),
        double number => Create(Double, BitConverter.DoubleToInt64Bits(number)),
        string text => Create(Text, Marshal.StringToBSTR(text)),
        int[] numbers => OfArray(WindowsSafeArray.FromValues(numbers, calls), Int32),
        double[] numbers => OfArray(WindowsSafeArray.FromValues(numbers, calls), Double),
        IWindowsRawElementProviderSimple[] providers => OfArray(WindowsSafeArray.FromObjects(providers, calls), Unknown),
        _ => FromOther(value),
    };

    /// <summary>Gets the value of a variant.</summary>
    /// <param name="variant">The variant, which stays with its owner.</param>
    /// <param name="calls">The array functions.</param>
    /// <returns>The value.</returns>
    /// <exception cref="ArgumentException">The variant has a type this provider does not read.</exception>
    internal static unsafe object? ToObject(in WindowsAutomationVariant variant, in WindowsSafeArrayCalls calls)
    {
        var bits = variant.Bits;
        var pointer = variant.Data;
        return variant.Type switch
        {
            Empty or Null => null,
            Boolean => (short)bits != 0,
            Int32 => (int)bits,
            Double => BitConverter.Int64BitsToDouble(bits),
            Text => pointer == 0 ? string.Empty : Marshal.PtrToStringBSTR(pointer),
            Unknown => ComInterfaceMarshaller<object>.ConvertToManaged((void*)pointer),
            Array | Int32 => WindowsSafeArray.ToValues<int>(pointer, calls),
            Array | Double => WindowsSafeArray.ToValues<double>(pointer, calls),
            Array | Unknown => WindowsSafeArray.ToObjects<object>(pointer, calls),
            _ => ToNumber(variant.Type, bits),
        };
    }

    /// <summary>Frees what a variant owns.</summary>
    /// <param name="variant">The variant.</param>
    /// <param name="calls">The array functions.</param>
    internal static void Free(in WindowsAutomationVariant variant, in WindowsSafeArrayCalls calls)
    {
        var pointer = variant.Data;
        if ((variant.Type & Array) != 0)
        {
            calls.Free(pointer, (ushort)(variant.Type & ~Array));
        }
        else if (variant.Type == Text)
        {
            Marshal.FreeBSTR(pointer);
        }
        else if (variant.Type == Unknown && pointer != 0)
        {
            _ = Marshal.Release(pointer);
        }
    }

    /// <summary>Gets a COM reference to an object.</summary>
    /// <typeparam name="T">The interface type.</typeparam>
    /// <param name="value">The object.</param>
    /// <returns>The reference, owned by the caller.</returns>
    internal static nint Reference<T>(T value)
        where T : class
    {
        unsafe
        {
            return (nint)ComInterfaceMarshaller<T>.ConvertToUnmanaged(value);
        }
    }

    /// <summary>Gets what of a value goes into the second part of the union.</summary>
    /// <param name="bits">The value.</param>
    /// <param name="pointerSize">The size of a pointer in bytes.</param>
    /// <returns>The high half on a 32-bit layout, and nothing on a 64-bit one, where the first part holds it all.</returns>
    internal static nint HighPart(long bits, int pointerSize) => pointerSize == sizeof(long) ? 0 : (nint)(bits >> HalfBits);

    /// <summary>Makes a variant.</summary>
    /// <param name="type">The variant type.</param>
    /// <param name="bits">The value, in the low bits.</param>
    /// <returns>The variant.</returns>
    private static WindowsAutomationVariant Create(ushort type, long bits) =>
        new(type, 0, 0, 0, unchecked((nint)bits), HighPart(bits, IntPtr.Size));

    /// <summary>Makes a variant from a value of a less common type.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The variant.</returns>
    private static WindowsAutomationVariant FromOther(object value) => value switch
    {
        Enum number => Create(Int32, (uint)Convert.ToInt32(number, System.Globalization.CultureInfo.InvariantCulture)),
        float number => Create(Single, (uint)BitConverter.SingleToInt32Bits(number)),
        long number => Create(Int64, number),
        short number => Create(Int16, (ushort)number),
        byte number => Create(Byte, number),
        uint number => Create(UInt32, number),

        // Only COM objects can cross: our providers, and the reserved values Windows gave us.
        IWindowsRawElementProviderSimple or IWindowsTextRangeProvider or ComObject => Create(Unknown, Reference(WindowsNativeProvider.Unwrap(value)!)),
        _ => default,
    };

    /// <summary>Gets the value of a variant of a less common number type.</summary>
    /// <param name="type">The variant type.</param>
    /// <param name="bits">The value bits.</param>
    /// <returns>The number.</returns>
    /// <exception cref="ArgumentException">The type is not a number.</exception>
    private static object ToNumber(ushort type, long bits) => type switch
    {
        // Each arm is boxed by itself: without the casts the switch would turn every number into a float.
        Int16 => (object)(short)bits,
        Single => (object)BitConverter.Int32BitsToSingle((int)bits),
        SByte => (object)(sbyte)bits,
        Byte => (object)(byte)bits,
        UInt16 => (object)(ushort)bits,
        UInt32 => (object)(uint)bits,
        Int64 => (object)bits,
        UInt64 => (object)(ulong)bits,
        _ => throw new ArgumentException($"The automation value type {type} is not supported.", nameof(type)),
    };
}
