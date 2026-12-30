// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>One item of a <see cref="StatusBar"/>.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class StatusBarItem : ContentControl
{
    /// <summary>Initializes a new instance of the <see cref="StatusBarItem"/> class.</summary>
    public StatusBarItem() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(StatusBarItem));
}
