// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A round, glossy toggle button.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class GelToggleButton : Microsoft.UI.Xaml.Controls.Primitives.ToggleButton
{
    /// <summary>Initializes a new instance of the <see cref="GelToggleButton"/> class.</summary>
    public GelToggleButton() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(GelToggleButton));
}
