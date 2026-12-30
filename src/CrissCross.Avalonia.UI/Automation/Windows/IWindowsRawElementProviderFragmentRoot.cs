// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>The managed contract of the UI Automation RawElementProviderFragmentRoot pattern.</summary>
public interface IWindowsRawElementProviderFragmentRoot
{
    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <param name="x">The native x argument.</param>
    /// <param name="y">The native y argument.</param>
    /// <returns>The native automation result.</returns>
    IWindowsRawElementProviderFragment? ElementProviderFromPoint(double x, double y);

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    IWindowsRawElementProviderFragment? GetFocus();
}
