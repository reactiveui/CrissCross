// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>A window with rounded corners, a backdrop material and content that can reach into the title bar.</summary>
public interface IFluentWindow : ICanShowMessages
{
    /// <summary>Gets or sets the corners of the window.</summary>
    WindowCornerPreference WindowCornerPreference { get; set; }

    /// <summary>Gets or sets the material behind the window.</summary>
    WindowBackdropType WindowBackdropType { get; set; }

    /// <summary>Gets or sets a value indicating whether the content reaches into the title bar.</summary>
    bool ExtendsContentIntoTitleBar { get; set; }
}
