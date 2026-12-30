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

/// <summary>The native side of <see cref="IWindowsRawElementProviderSimple"/>, with the same identifier and method order.</summary>
[GeneratedComInterface]
[Guid("d6dd68d1-86fd-4332-8666-9abedea2d24c")]
internal partial interface INativeRawElementProviderSimple
{
    /// <summary>The <c>GetProviderOptions</c> slot.</summary>
    /// <returns>The result of <c>GetProviderOptions</c>.</returns>
    [return: MarshalAs(UnmanagedType.I4)]
    int GetProviderOptions();

    /// <summary>The <c>GetPatternProvider</c> slot.</summary>
    /// <param name="patternId">The <c>patternId</c> argument.</param>
    /// <returns>The result of <c>GetPatternProvider</c>.</returns>
    [return: MarshalUsing(typeof(ComInterfaceMarshaller<object>))]
    object? GetPatternProvider(int patternId);

    /// <summary>The <c>GetPropertyValue</c> slot.</summary>
    /// <param name="propertyId">The <c>propertyId</c> argument.</param>
    /// <returns>The result of <c>GetPropertyValue</c>.</returns>
    [return: MarshalUsing(typeof(WindowsVariantMarshaller))]
    object? GetPropertyValue(int propertyId);

    /// <summary>The <c>GetHostRawElementProvider</c> slot.</summary>
    /// <returns>The result of <c>GetHostRawElementProvider</c>.</returns>
    INativeRawElementProviderSimple? GetHostRawElementProvider();
}
