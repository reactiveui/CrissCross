// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>Passes an array of numbers across source generated COM as a SAFEARRAY.</summary>
/// <typeparam name="T">The element type: <see cref="int"/> or <see cref="double"/>.</typeparam>
[CustomMarshaller(typeof(CustomMarshallerAttribute.GenericPlaceholder[]), MarshalMode.Default, typeof(WindowsSafeArrayMarshaller<>))]
internal static class WindowsSafeArrayMarshaller<T>
    where T : unmanaged
{
    /// <summary>Makes the array of values.</summary>
    /// <param name="values">The values.</param>
    /// <returns>The array, or zero for no values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static nint ConvertToUnmanaged(T[]? values) => values is null ? 0 : WindowsSafeArray.FromValues(values, WindowsSafeArrayCalls.Current);

    /// <summary>Gets the values of an array.</summary>
    /// <param name="value">The array.</param>
    /// <returns>The values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static T[] ConvertToManaged(nint value) => value == 0 ? [] : WindowsSafeArray.ToValues<T>(value, WindowsSafeArrayCalls.Current);

    /// <summary>Frees an array the generated code owns.</summary>
    /// <param name="value">The array.</param>
    internal static void Free(nint value)
    {
        if (value == 0)
        {
            return;
        }

        WindowsSafeArrayCalls.Current.Free(value, WindowsSafeArray.VariantType<T>());
    }
}
