// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;
#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>A navigation control whose host can be assigned by the shared navigation code.</summary>
internal interface INavigationUserControlHost : INavigationUserControl
{
    /// <summary>Gets or sets the host, which is null until the control has loaded.</summary>
    new ViewModelRoutedViewHost? NavigationFrame { get; set; }
}
