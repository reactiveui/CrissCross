// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>The managed contract of the UI Automation ValueProvider pattern.</summary>
public interface IWindowsValueProvider
{
    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <param name="value">The native value argument.</param>
    void SetValue(string value);

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    string ReadValue();

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    bool ReadIsReadOnly();
}
