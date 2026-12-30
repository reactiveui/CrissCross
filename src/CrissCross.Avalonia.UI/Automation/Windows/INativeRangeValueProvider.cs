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

/// <summary>The native side of <see cref="IWindowsRangeValueProvider"/>, with the same identifier and method order.</summary>
[GeneratedComInterface]
[Guid("36dc7aef-33e6-4691-afe1-2be7274b3d33")]
internal partial interface INativeRangeValueProvider
{
    /// <summary>The <c>SetValue</c> slot.</summary>
    /// <param name="value">The <c>value</c> argument.</param>
    void SetValue(double value);

    /// <summary>The <c>ReadValue</c> slot.</summary>
    /// <returns>The result of <c>ReadValue</c>.</returns>
    double ReadValue();

    /// <summary>The <c>ReadIsReadOnly</c> slot.</summary>
    /// <returns>The result of <c>ReadIsReadOnly</c>.</returns>
    [return: MarshalAs(UnmanagedType.Bool)]
    bool ReadIsReadOnly();

    /// <summary>The <c>GetMaximum</c> slot.</summary>
    /// <returns>The result of <c>GetMaximum</c>.</returns>
    double GetMaximum();

    /// <summary>The <c>GetMinimum</c> slot.</summary>
    /// <returns>The result of <c>GetMinimum</c>.</returns>
    double GetMinimum();

    /// <summary>The <c>GetLargeChange</c> slot.</summary>
    /// <returns>The result of <c>GetLargeChange</c>.</returns>
    double GetLargeChange();

    /// <summary>The <c>GetSmallChange</c> slot.</summary>
    /// <returns>The result of <c>GetSmallChange</c>.</returns>
    double GetSmallChange();
}
