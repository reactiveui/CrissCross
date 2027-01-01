// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>Declares blittable native UI Automation entry points.</summary>
[SupportedOSPlatform("windows")]
internal static partial class NativeMethods
{
    /// <summary>Returns a provider for a native accessibility request.</summary>
    /// <param name="hwnd">The window.</param>
    /// <param name="wordParameter">The word parameter.</param>
    /// <param name="longParameter">The long parameter.</param>
    /// <param name="provider">The native provider pointer.</param>
    /// <returns>The message result.</returns>
    [LibraryImport("UIAutomationCore.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial nint UiaReturnRawElementProvider(nint hwnd, nint wordParameter, nint longParameter, nint provider);

    /// <summary>Gets the native host provider.</summary>
    /// <param name="hwnd">The window.</param>
    /// <param name="provider">The returned provider.</param>
    /// <returns>The HRESULT.</returns>
    [LibraryImport("UIAutomationCore.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial int UiaHostProviderFromHwnd(nint hwnd, out nint provider);

    /// <summary>Raises an automation event.</summary>
    /// <param name="provider">The provider.</param>
    /// <param name="eventId">The event identifier.</param>
    /// <returns>The HRESULT.</returns>
    [LibraryImport("UIAutomationCore.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial int UiaRaiseAutomationEvent(nint provider, int eventId);

    /// <summary>Raises a property event.</summary>
    /// <param name="provider">The provider.</param>
    /// <param name="propertyId">The property identifier.</param>
    /// <param name="oldValue">The old native VARIANT.</param>
    /// <param name="newValue">The new native VARIANT.</param>
    /// <returns>The HRESULT.</returns>
    [LibraryImport("UIAutomationCore.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial int UiaRaiseAutomationPropertyChangedEvent(
        nint provider,
        int propertyId,
        WindowsAutomationVariant oldValue,
        WindowsAutomationVariant newValue);

    /// <summary>Raises a structure event.</summary>
    /// <param name="provider">The provider.</param>
    /// <param name="changeType">The structure change.</param>
    /// <param name="runtimeId">The runtime identifier pointer.</param>
    /// <param name="runtimeIdLength">The runtime identifier length.</param>
    /// <returns>The HRESULT.</returns>
    [LibraryImport("UIAutomationCore.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial int UiaRaiseStructureChangedEvent(nint provider, WindowsStructureChangeType changeType, nint runtimeId, int runtimeIdLength);

    /// <summary>Gets the reserved mixed attribute value.</summary>
    /// <param name="value">The owned COM value.</param>
    /// <returns>The HRESULT.</returns>
    [LibraryImport("UIAutomationCore.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial int UiaGetReservedMixedAttributeValue(out nint value);

    /// <summary>Gets the reserved unsupported attribute value.</summary>
    /// <param name="value">The owned COM value.</param>
    /// <returns>The HRESULT.</returns>
    [LibraryImport("UIAutomationCore.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial int UiaGetReservedNotSupportedValue(out nint value);

    /// <summary>Releases a native VARIANT's owned contents.</summary>
    /// <param name="value">The VARIANT address.</param>
    /// <returns>The HRESULT.</returns>
    [LibraryImport("oleaut32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial int VariantClear(nint value);

    /// <summary>Creates a one-dimensional native array with its values set to zero.</summary>
    /// <param name="variantType">The VARIANT type of the values.</param>
    /// <param name="lowerBound">The index of the first value.</param>
    /// <param name="elements">The number of values.</param>
    /// <returns>The owned SAFEARRAY address, or zero when there is not enough memory.</returns>
    [LibraryImport("oleaut32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial nint SafeArrayCreateVector(ushort variantType, int lowerBound, uint elements);

    /// <summary>Locks a native array and gets the address of its values.</summary>
    /// <param name="array">The SAFEARRAY address.</param>
    /// <param name="data">The address of the first value, valid until the array is unlocked.</param>
    /// <returns>The HRESULT.</returns>
    [LibraryImport("oleaut32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial int SafeArrayAccessData(nint array, out nint data);

    /// <summary>Unlocks a native array that <see cref="SafeArrayAccessData"/> locked.</summary>
    /// <param name="array">The SAFEARRAY address.</param>
    /// <returns>The HRESULT.</returns>
    [LibraryImport("oleaut32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static partial int SafeArrayUnaccessData(nint array);

    /// <summary>Makes a vector that counts from zero.</summary>
    /// <param name="variantType">The variant type of the elements.</param>
    /// <param name="length">The number of elements.</param>
    /// <returns>The array.</returns>
    /// <exception cref="InvalidOperationException">Windows could not make the array.</exception>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static nint CreateArray(ushort variantType, int length) => RequireArray(SafeArrayCreateVector(variantType, 0, (uint)length));

    /// <summary>Checks Windows made an array.</summary>
    /// <param name="array">The array Windows gave.</param>
    /// <returns>The array.</returns>
    /// <exception cref="InvalidOperationException">Windows gave no array.</exception>
    internal static nint RequireArray(nint array) =>
        array != 0 ? array : throw new InvalidOperationException("Windows could not make an automation array.");

    /// <summary>Locks an array.</summary>
    /// <param name="array">The array.</param>
    /// <returns>Its elements.</returns>
    [ExcludeFromCodeCoverage]
    internal static nint LockArray(nint array)
    {
        Marshal.ThrowExceptionForHR(SafeArrayAccessData(array, out var data));
        return data;
    }

    /// <summary>Unlocks an array.</summary>
    /// <param name="array">The array.</param>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void UnlockArray(nint array) => Marshal.ThrowExceptionForHR(SafeArrayUnaccessData(array));

    /// <summary>Frees an array by clearing a variant that holds it.</summary>
    /// <param name="array">The array.</param>
    /// <param name="variantType">The variant type of the elements.</param>
    [ExcludeFromCodeCoverage]
    internal static unsafe void FreeArray(nint array, ushort variantType)
    {
        var holder = WindowsVariant.OfArray(array, variantType);
        _ = VariantClear((nint)(&holder));
    }
}
