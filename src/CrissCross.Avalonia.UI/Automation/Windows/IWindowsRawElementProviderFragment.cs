// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>The managed contract of the UI Automation RawElementProviderFragment pattern.</summary>
public interface IWindowsRawElementProviderFragment
{
    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <param name="direction">The native direction argument.</param>
    /// <returns>The native automation result.</returns>
    IWindowsRawElementProviderFragment? Navigate(WindowsNavigateDirection direction);

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    int[]
    GetRuntimeId();

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    WindowsAutomationRect GetBoundingRectangle();

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    IWindowsRawElementProviderFragmentRoot[]
    GetEmbeddedFragmentRoots();

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    void SetFocus();

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    IWindowsRawElementProviderFragmentRoot GetFragmentRoot();
}
