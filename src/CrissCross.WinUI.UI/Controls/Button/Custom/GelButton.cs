// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A round, glossy button.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class GelButton : Microsoft.UI.Xaml.Controls.Button
{
    /// <summary>Initializes a new instance of the <see cref="GelButton"/> class.</summary>
    public GelButton() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(GelButton));
}
