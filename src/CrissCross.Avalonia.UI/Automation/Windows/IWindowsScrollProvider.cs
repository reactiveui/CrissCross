// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>The managed contract of the UI Automation ScrollProvider pattern.</summary>
public interface IWindowsScrollProvider
{
    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <param name="horizontalAmount">The native horizontalAmount argument.</param>
    /// <param name="verticalAmount">The native verticalAmount argument.</param>
    void Scroll(int horizontalAmount, int verticalAmount);

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <param name="horizontalPercent">The native horizontalPercent argument.</param>
    /// <param name="verticalPercent">The native verticalPercent argument.</param>
    void SetScrollPercent(double horizontalPercent, double verticalPercent);

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    double GetHorizontalScrollPercent();

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    double GetVerticalScrollPercent();

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    double GetHorizontalViewSize();

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    double GetVerticalViewSize();

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    bool ReadHorizontallyScrollable();

    /// <summary>Exposes the corresponding native UI Automation operation.</summary>
    /// <returns>The native automation result.</returns>
    bool ReadVerticallyScrollable();
}
