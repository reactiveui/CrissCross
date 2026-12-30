// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The control at the root of a window.</summary>
public interface IWindowChrome
{
    /// <summary>Gets or sets the title of the window.</summary>
    string Title { get; set; }

    /// <summary>Gets the control that the window shows.</summary>
    Microsoft.UI.Xaml.Controls.ContentControl Element { get; }
}
