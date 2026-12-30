// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <content>Picks the WinUI style of the control.</content>
public partial class Alarms
{
    /// <summary>Initializes a new instance of the <see cref="Alarms"/> class.</summary>
    public Alarms() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(Alarms));
}
