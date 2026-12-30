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

/// <summary>The native side of <see cref="IWindowsTextProvider"/>, with the same identifier and method order.</summary>
[GeneratedComInterface]
[Guid("3589c92c-63f3-4367-99bb-ada653b77cf2")]
internal partial interface INativeTextProvider
{
    /// <summary>The <c>GetSelection</c> slot.</summary>
    /// <returns>The result of <c>GetSelection</c>.</returns>
    [return: MarshalUsing(typeof(WindowsSafeArrayUnknownMarshaller))]
    object[] GetSelection();

    /// <summary>The <c>GetVisibleRanges</c> slot.</summary>
    /// <returns>The result of <c>GetVisibleRanges</c>.</returns>
    [return: MarshalUsing(typeof(WindowsSafeArrayUnknownMarshaller))]
    object[] GetVisibleRanges();

    /// <summary>The <c>RangeFromChild</c> slot.</summary>
    /// <param name="childElement">The <c>childElement</c> argument.</param>
    /// <returns>The result of <c>RangeFromChild</c>.</returns>
    INativeTextRangeProvider RangeFromChild(INativeRawElementProviderSimple childElement);

    /// <summary>The <c>RangeFromPoint</c> slot.</summary>
    /// <param name="point">The <c>point</c> argument.</param>
    /// <returns>The result of <c>RangeFromPoint</c>.</returns>
    INativeTextRangeProvider RangeFromPoint(WindowsAutomationPoint point);

    /// <summary>The <c>GetDocumentRange</c> slot.</summary>
    /// <returns>The result of <c>GetDocumentRange</c>.</returns>
    INativeTextRangeProvider GetDocumentRange();

    /// <summary>The <c>GetSupportedTextSelection</c> slot.</summary>
    /// <returns>The result of <c>GetSupportedTextSelection</c>.</returns>
    [return: MarshalAs(UnmanagedType.I4)]
    int GetSupportedTextSelection();
}
