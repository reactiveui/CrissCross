// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>The managed contract of the UI Automation GridProvider pattern.</summary>
public interface IWindowsGridProvider
{
    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <param name="row">The native row argument.</param>
    /// <param name="column">The native column argument.</param>
    /// <returns>The native automation result.</returns>
    IWindowsRawElementProviderSimple GetItem(int row, int column);

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    int GetRowCount();

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    int GetColumnCount();
}
