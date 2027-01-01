// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using CrissCross.ControlRules;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
using System.Runtime.CompilerServices;
using System.Windows.Media.Animation;

namespace CrissCross.Reactive.WPF.UI;
#else
using System.Runtime.CompilerServices;
using System.Windows.Media.Animation;

namespace CrissCross.WPF.UI;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class AppBar
{
    /// <summary>Identifies the dependency property that keeps the bar open on outside clicks.</summary>
    public static readonly DependencyProperty AppBarIsStickyProperty = DependencyProperty.Register(
        nameof(AppBarIsSticky),
        typeof(bool),
        typeof(AppBar),
        new(false));

    /// <summary>The values that change while the instance is in use.</summary>
    private AppBarState _state;

    /// <summary>Gets a value indicating whether the bar stays open when the user clicks outside it.</summary>
    /// <value><c>true</c> to stay open; otherwise, <c>false</c>, the default.</value>
    [Description("Gets the AppBar Sticky state.")]
    [Category("CrissCross")]
    public bool AppBarIsSticky
    {
        get => (bool)GetValue(AppBarIsStickyProperty);
        private set => SetValue(AppBarIsStickyProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the elements shown on the left side of the bar.</summary>
    [Description("Gets or sets the AppBarLeft content.")]
    [Category("CrissCross")]
    public ObservableCollection<FrameworkElement> AppBarLeft
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(AppBarLeftProperty);
        set => SetValue(AppBarLeftProperty, value);
    }

    /// <summary>Gets or sets the elements shown on the right side of the bar.</summary>
    [Description("Gets or sets the AppBarRight content.")]
    [Category("CrissCross")]
    public ObservableCollection<FrameworkElement> AppBarRight
    {
        get => (ObservableCollection<FrameworkElement>)GetValue(AppBarRightProperty);
        set => SetValue(AppBarRightProperty, value);
    }
}
