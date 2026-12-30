// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Brush = Microsoft.UI.Xaml.Media.Brush;

namespace CrissCross.Reactive.WinUI.UI.Markup;
#elif CRISSCROSS_WINUI
using Brush = Microsoft.UI.Xaml.Media.Brush;

namespace CrissCross.WinUI.UI.Markup;
#elif REACTIVELIST_REACTIVE
using Brush = System.Windows.Media.Brush;

namespace CrissCross.Reactive.WPF.UI.Markup;
#else
using Brush = System.Windows.Media.Brush;

namespace CrissCross.WPF.UI.Markup;
#endif

/// <summary>
/// An element with a background or foreground of its own that takes the design-time brushes. Elements that derive
/// from the framework's control, panel, border and text types do not need it.
/// </summary>
public interface IDesignBrushTarget
{
    /// <summary>Shows a design-time brush in the XAML designer.</summary>
    /// <param name="property">The name of the property, "Background" or "Foreground".</param>
    /// <param name="brush">The brush, or <see langword="null"/> for none.</param>
    void ApplyDesignBrush(string property, Brush? brush);
}
