// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>The managed contract of the UI Automation TextProvider pattern.</summary>
public interface IWindowsTextProvider
{
    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    IWindowsTextRangeProvider[]
    GetSelection();

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    IWindowsTextRangeProvider[]
    GetVisibleRanges();

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <param name="childElement">The native childElement argument.</param>
    /// <returns>The native automation result.</returns>
    IWindowsTextRangeProvider RangeFromChild(IWindowsRawElementProviderSimple childElement);

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <param name="point">The native point argument.</param>
    /// <returns>The native automation result.</returns>
    IWindowsTextRangeProvider RangeFromPoint(WindowsAutomationPoint point);

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    IWindowsTextRangeProvider GetDocumentRange();

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    WindowsSupportedTextSelection GetSupportedTextSelection();
}
