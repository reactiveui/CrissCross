// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>The managed contract of the UI Automation RawElementProviderSimple pattern.</summary>
public interface IWindowsRawElementProviderSimple
{
    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    int GetProviderOptions();

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <param name="patternId">The native patternId argument.</param>
    /// <returns>The native automation result.</returns>
    object? GetPatternProvider(int patternId);

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <param name="propertyId">The native propertyId argument.</param>
    /// <returns>The native automation result.</returns>
    object? GetPropertyValue(int propertyId);

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    IWindowsRawElementProviderSimple? GetHostRawElementProvider();
}
