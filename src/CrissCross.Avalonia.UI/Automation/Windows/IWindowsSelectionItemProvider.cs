// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>The managed contract of the UI Automation SelectionItemProvider pattern.</summary>
public interface IWindowsSelectionItemProvider
{
    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    void Select();

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    void AddToSelection();

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    void RemoveFromSelection();

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    bool ReadIsSelected();

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    IWindowsRawElementProviderSimple? GetSelectionContainer();
}
