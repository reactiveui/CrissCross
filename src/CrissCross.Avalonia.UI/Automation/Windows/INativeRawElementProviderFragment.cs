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

/// <summary>The native side of <see cref="IWindowsRawElementProviderFragment"/>, with the same identifier and method order.</summary>
[GeneratedComInterface]
[Guid("f7063da8-8359-439c-9297-bbc5299a7d87")]
internal partial interface INativeRawElementProviderFragment
{
    /// <summary>The <c>Navigate</c> slot.</summary>
    /// <param name="direction">The <c>direction</c> argument.</param>
    /// <returns>The result of <c>Navigate</c>.</returns>
    INativeRawElementProviderFragment? Navigate(WindowsNavigateDirection direction);

    /// <summary>The <c>GetRuntimeId</c> slot.</summary>
    /// <returns>The result of <c>GetRuntimeId</c>.</returns>
    [return: MarshalUsing(typeof(WindowsSafeArrayMarshaller<int>))]
    int[] GetRuntimeId();

    /// <summary>The <c>GetBoundingRectangle</c> slot.</summary>
    /// <returns>The result of <c>GetBoundingRectangle</c>.</returns>
    WindowsAutomationRect GetBoundingRectangle();

    /// <summary>The <c>GetEmbeddedFragmentRoots</c> slot.</summary>
    /// <returns>The result of <c>GetEmbeddedFragmentRoots</c>.</returns>
    [return: MarshalUsing(typeof(WindowsSafeArrayUnknownMarshaller))]
    object[] GetEmbeddedFragmentRoots();

    /// <summary>The <c>SetFocus</c> slot.</summary>
    void SetFocus();

    /// <summary>The <c>GetFragmentRoot</c> slot.</summary>
    /// <returns>The result of <c>GetFragmentRoot</c>.</returns>
    INativeRawElementProviderFragmentRoot GetFragmentRoot();
}
