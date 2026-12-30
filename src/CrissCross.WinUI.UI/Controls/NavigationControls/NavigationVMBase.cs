// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Provides shared item, expansion, and filtering properties for WinUI navigation controls.</summary>
/// <seealso cref="Microsoft.UI.Xaml.Controls.Control" />
[DebuggerDisplay("NavigationVMBase: {ItemsSource}")]
public partial class NavigationVMBase : Microsoft.UI.Xaml.Controls.Control, INavigationList
{
    /// <summary>Gets or sets the items shown by the navigation control.</summary>
    /// <value>The items to display. Assigning a new source applies any nonempty filter.</value>
    [Bindable(true)]
    [Category("Content")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IEnumerable<NavigationModel>? ItemsSource
    {
        get => (IEnumerable<NavigationModel>?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }
}
