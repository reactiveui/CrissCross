// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A window that can draw its content into the title bar.</summary>
public interface IFluentWindow
{
    /// <summary>Gets or sets a value indicating whether the content reaches into the title bar.</summary>
    bool ExtendsContentIntoTitleBar { get; set; }
}
