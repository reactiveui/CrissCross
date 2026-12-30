// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>Copies values into and out of the one-dimensional arrays (SAFEARRAY) of UI Automation.</summary>
internal static class WindowsSafeArray
{
    /// <summary>The offset of the element count in a 64-bit array.</summary>
    private const int CountOffset64 = 24;

    /// <summary>The offset of the element count in a 32-bit array.</summary>
    private const int CountOffset32 = 16;

    /// <summary>Gets the offset of the element count in an array: after the descriptor and the data pointer.</summary>
    internal static int CountOffset => CountOffsetFor(IntPtr.Size);

    /// <summary>Gets the offset of the element count in an array of a pointer size.</summary>
    /// <param name="pointerSize">The size of a pointer in bytes.</param>
    /// <returns>The offset.</returns>
    internal static int CountOffsetFor(int pointerSize) => pointerSize == sizeof(long) ? CountOffset64 : CountOffset32;

    /// <summary>Makes an array of numbers.</summary>
    /// <typeparam name="T">The element type: <see cref="int"/> or <see cref="double"/>.</typeparam>
    /// <param name="values">The values.</param>
    /// <param name="calls">The array functions.</param>
    /// <returns>The array, owned by the caller.</returns>
    internal static unsafe nint FromValues<T>(ReadOnlySpan<T> values, in WindowsSafeArrayCalls calls)
        where T : unmanaged
    {
        var variantType = VariantType<T>();
        var array = calls.Create(variantType, values.Length);
        var filled = false;
        try
        {
            var data = calls.Lock(array);
            values.CopyTo(new((void*)data, values.Length));
            calls.Unlock(array);
            filled = true;
            return array;
        }
        finally
        {
            if (!filled)
            {
                calls.Free(array, variantType);
            }
        }
    }

    /// <summary>Copies the numbers out of an array.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="array">The array, which stays with its owner.</param>
    /// <param name="calls">The array functions.</param>
    /// <returns>The values.</returns>
    internal static unsafe T[] ToValues<T>(nint array, in WindowsSafeArrayCalls calls)
        where T : unmanaged
    {
        var values = new T[Marshal.ReadInt32(array, CountOffset)];
        var data = calls.Lock(array);
        new ReadOnlySpan<T>((void*)data, values.Length).CopyTo(values);
        calls.Unlock(array);
        return values;
    }

    /// <summary>Makes an array of COM references.</summary>
    /// <typeparam name="T">The interface type.</typeparam>
    /// <param name="values">The objects.</param>
    /// <param name="calls">The array functions.</param>
    /// <returns>The array, owned by the caller. Freeing it releases each reference.</returns>
    internal static unsafe nint FromObjects<T>(ReadOnlySpan<T> values, in WindowsSafeArrayCalls calls)
        where T : class
    {
        var array = calls.Create(WindowsVariant.Unknown, values.Length);
        var filled = false;
        var locked = false;
        try
        {
            var data = (nint*)calls.Lock(array);
            locked = true;
            for (var i = 0; i < values.Length; i++)
            {
                // Freeing the array releases the slots filled so far, so a failure here leaks nothing.
                data[i] = WindowsVariant.Reference(WindowsNativeProvider.Unwrap(values[i])!);
            }

            locked = false;
            calls.Unlock(array);
            filled = true;
            return array;
        }
        finally
        {
            if (!filled)
            {
                if (locked)
                {
                    calls.Unlock(array);
                }

                calls.Free(array, WindowsVariant.Unknown);
            }
        }
    }

    /// <summary>Gets the objects of an array of COM references.</summary>
    /// <typeparam name="T">The interface type.</typeparam>
    /// <param name="array">The array, which stays with its owner.</param>
    /// <param name="calls">The array functions.</param>
    /// <returns>The objects.</returns>
    internal static unsafe T[] ToObjects<T>(nint array, in WindowsSafeArrayCalls calls)
        where T : class
    {
        var values = new T[Marshal.ReadInt32(array, CountOffset)];
        var data = (nint*)calls.Lock(array);
        try
        {
            for (var i = 0; i < values.Length; i++)
            {
                values[i] = ComInterfaceMarshaller<T>.ConvertToManaged((void*)data[i])!;
            }
        }
        finally
        {
            calls.Unlock(array);
        }

        return values;
    }

    /// <summary>Gets the variant type of a number type.</summary>
    /// <typeparam name="T">The number type.</typeparam>
    /// <returns>The variant type.</returns>
    /// <exception cref="NotSupportedException">The type is neither <see cref="int"/> nor <see cref="double"/>.</exception>
    internal static ushort VariantType<T>()
        where T : unmanaged
    {
        if (typeof(T) == typeof(int))
        {
            return WindowsVariant.Int32;
        }

        return typeof(T) == typeof(double) ? WindowsVariant.Double : throw new NotSupportedException("The array element type is not supported.");
    }
}
