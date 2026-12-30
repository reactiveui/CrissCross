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

/// <summary>Passes an object across source generated COM as a VARIANT.</summary>
[CustomMarshaller(typeof(object), MarshalMode.Default, typeof(WindowsVariantMarshaller))]
internal static class WindowsVariantMarshaller
{
    /// <summary>Makes the variant of a value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The variant.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static WindowsAutomationVariant ConvertToUnmanaged(object? value) => WindowsVariant.From(value, WindowsSafeArrayCalls.Current);

    /// <summary>Gets the value of a variant.</summary>
    /// <param name="value">The variant.</param>
    /// <returns>The value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static object? ConvertToManaged(WindowsAutomationVariant value) => WindowsVariant.ToObject(in value, WindowsSafeArrayCalls.Current);

    /// <summary>Frees a variant the generated code owns.</summary>
    /// <param name="value">The variant.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void Free(WindowsAutomationVariant value) => WindowsVariant.Free(in value, WindowsSafeArrayCalls.Current);
}
