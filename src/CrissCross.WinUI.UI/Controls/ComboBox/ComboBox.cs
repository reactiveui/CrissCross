// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows the selected item and a list of items to choose from.</summary>
/// <seealso cref="Microsoft.UI.Xaml.Controls.ComboBox" />
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class ComboBox : Microsoft.UI.Xaml.Controls.ComboBox
{
    /// <summary>Initializes a new instance of the <see cref="ComboBox"/> class.</summary>
    public ComboBox() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(ComboBox));
}
