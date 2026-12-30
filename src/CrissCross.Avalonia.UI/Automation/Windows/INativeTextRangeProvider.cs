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

/// <summary>The native side of <see cref="IWindowsTextRangeProvider"/>, with the same identifier and method order.</summary>
[GeneratedComInterface]
[Guid("5347ad7b-c355-46f8-aff5-909033582f63")]
internal partial interface INativeTextRangeProvider
{
    /// <summary>The <c>Clone</c> slot.</summary>
    /// <returns>The result of <c>Clone</c>.</returns>
    INativeTextRangeProvider Clone();

    /// <summary>The <c>Compare</c> slot.</summary>
    /// <param name="range">The <c>range</c> argument.</param>
    /// <returns>The result of <c>Compare</c>.</returns>
    [return: MarshalAs(UnmanagedType.Bool)]
    bool Compare(INativeTextRangeProvider range);

    /// <summary>The <c>CompareEndpoints</c> slot.</summary>
    /// <param name="endpoint">The <c>endpoint</c> argument.</param>
    /// <param name="targetRange">The <c>targetRange</c> argument.</param>
    /// <param name="targetEndpoint">The <c>targetEndpoint</c> argument.</param>
    /// <returns>The result of <c>CompareEndpoints</c>.</returns>
    [return: MarshalAs(UnmanagedType.I4)]
    int CompareEndpoints(
        WindowsTextPatternRangeEndpoint endpoint,
        INativeTextRangeProvider targetRange,
        WindowsTextPatternRangeEndpoint targetEndpoint);

    /// <summary>The <c>ExpandToEnclosingUnit</c> slot.</summary>
    /// <param name="unit">The <c>unit</c> argument.</param>
    void ExpandToEnclosingUnit(WindowsTextUnit unit);

    /// <summary>The <c>FindAttribute</c> slot.</summary>
    /// <param name="attributeId">The <c>attributeId</c> argument.</param>
    /// <param name="value">The <c>value</c> argument.</param>
    /// <param name="backward">The <c>backward</c> argument.</param>
    /// <returns>The result of <c>FindAttribute</c>.</returns>
    INativeTextRangeProvider? FindAttribute(
        int attributeId,
        [MarshalUsing(typeof(WindowsVariantMarshaller))] object value,
        [MarshalAs(UnmanagedType.Bool)] bool backward);

    /// <summary>The <c>FindText</c> slot.</summary>
    /// <param name="text">The <c>text</c> argument.</param>
    /// <param name="backward">The <c>backward</c> argument.</param>
    /// <param name="ignoreCase">The <c>ignoreCase</c> argument.</param>
    /// <returns>The result of <c>FindText</c>.</returns>
    INativeTextRangeProvider? FindText(
        [MarshalAs(UnmanagedType.BStr)] string text,
        [MarshalAs(UnmanagedType.Bool)] bool backward,
        [MarshalAs(UnmanagedType.Bool)] bool ignoreCase);

    /// <summary>The <c>GetAttributeValue</c> slot.</summary>
    /// <param name="attributeId">The <c>attributeId</c> argument.</param>
    /// <returns>The result of <c>GetAttributeValue</c>.</returns>
    [return: MarshalUsing(typeof(WindowsVariantMarshaller))]
    object GetAttributeValue(int attributeId);

    /// <summary>The <c>GetBoundingRectangles</c> slot.</summary>
    /// <returns>The result of <c>GetBoundingRectangles</c>.</returns>
    [return: MarshalUsing(typeof(WindowsSafeArrayMarshaller<double>))]
    double[] GetBoundingRectangles();

    /// <summary>The <c>GetEnclosingElement</c> slot.</summary>
    /// <returns>The result of <c>GetEnclosingElement</c>.</returns>
    INativeRawElementProviderSimple GetEnclosingElement();

    /// <summary>The <c>GetText</c> slot.</summary>
    /// <param name="maxLength">The <c>maxLength</c> argument.</param>
    /// <returns>The result of <c>GetText</c>.</returns>
    [return: MarshalAs(UnmanagedType.BStr)]
    string GetText(int maxLength);

    /// <summary>The <c>Move</c> slot.</summary>
    /// <param name="unit">The <c>unit</c> argument.</param>
    /// <param name="count">The <c>count</c> argument.</param>
    /// <returns>The result of <c>Move</c>.</returns>
    [return: MarshalAs(UnmanagedType.I4)]
    int Move(WindowsTextUnit unit, int count);

    /// <summary>The <c>MoveEndpointByUnit</c> slot.</summary>
    /// <param name="endpoint">The <c>endpoint</c> argument.</param>
    /// <param name="unit">The <c>unit</c> argument.</param>
    /// <param name="count">The <c>count</c> argument.</param>
    /// <returns>The result of <c>MoveEndpointByUnit</c>.</returns>
    [return: MarshalAs(UnmanagedType.I4)]
    int MoveEndpointByUnit(WindowsTextPatternRangeEndpoint endpoint, WindowsTextUnit unit, int count);

    /// <summary>The <c>MoveEndpointByRange</c> slot.</summary>
    /// <param name="endpoint">The <c>endpoint</c> argument.</param>
    /// <param name="targetRange">The <c>targetRange</c> argument.</param>
    /// <param name="targetEndpoint">The <c>targetEndpoint</c> argument.</param>
    void MoveEndpointByRange(
        WindowsTextPatternRangeEndpoint endpoint,
        INativeTextRangeProvider targetRange,
        WindowsTextPatternRangeEndpoint targetEndpoint);

    /// <summary>The <c>Select</c> slot.</summary>
    void Select();

    /// <summary>The <c>AddToSelection</c> slot.</summary>
    void AddToSelection();

    /// <summary>The <c>RemoveFromSelection</c> slot.</summary>
    void RemoveFromSelection();

    /// <summary>The <c>ScrollIntoView</c> slot.</summary>
    /// <param name="alignToTop">The <c>alignToTop</c> argument.</param>
    void ScrollIntoView([MarshalAs(UnmanagedType.Bool)] bool alignToTop);

    /// <summary>The <c>GetChildren</c> slot.</summary>
    /// <returns>The result of <c>GetChildren</c>.</returns>
    [return: MarshalUsing(typeof(WindowsSafeArrayUnknownMarshaller))]
    object[] GetChildren();
}
