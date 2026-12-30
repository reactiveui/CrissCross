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

/// <summary>The native side of <see cref="IWindowsScrollProvider"/>, with the same identifier and method order.</summary>
[GeneratedComInterface]
[Guid("b38b8077-1fc3-42a5-8cae-d40c2215055a")]
internal partial interface INativeScrollProvider
{
    /// <summary>The <c>Scroll</c> slot.</summary>
    /// <param name="horizontalAmount">The <c>horizontalAmount</c> argument.</param>
    /// <param name="verticalAmount">The <c>verticalAmount</c> argument.</param>
    void Scroll(int horizontalAmount, int verticalAmount);

    /// <summary>The <c>SetScrollPercent</c> slot.</summary>
    /// <param name="horizontalPercent">The <c>horizontalPercent</c> argument.</param>
    /// <param name="verticalPercent">The <c>verticalPercent</c> argument.</param>
    void SetScrollPercent(double horizontalPercent, double verticalPercent);

    /// <summary>The <c>GetHorizontalScrollPercent</c> slot.</summary>
    /// <returns>The result of <c>GetHorizontalScrollPercent</c>.</returns>
    double GetHorizontalScrollPercent();

    /// <summary>The <c>GetVerticalScrollPercent</c> slot.</summary>
    /// <returns>The result of <c>GetVerticalScrollPercent</c>.</returns>
    double GetVerticalScrollPercent();

    /// <summary>The <c>GetHorizontalViewSize</c> slot.</summary>
    /// <returns>The result of <c>GetHorizontalViewSize</c>.</returns>
    double GetHorizontalViewSize();

    /// <summary>The <c>GetVerticalViewSize</c> slot.</summary>
    /// <returns>The result of <c>GetVerticalViewSize</c>.</returns>
    double GetVerticalViewSize();

    /// <summary>The <c>ReadHorizontallyScrollable</c> slot.</summary>
    /// <returns>The result of <c>ReadHorizontallyScrollable</c>.</returns>
    [return: MarshalAs(UnmanagedType.Bool)]
    bool ReadHorizontallyScrollable();

    /// <summary>The <c>ReadVerticallyScrollable</c> slot.</summary>
    /// <returns>The result of <c>ReadVerticallyScrollable</c>.</returns>
    [return: MarshalAs(UnmanagedType.Bool)]
    bool ReadVerticallyScrollable();
}
