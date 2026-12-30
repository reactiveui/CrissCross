// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Describes an icon that can be created as many times as it is shown.</summary>
public interface IIconSource
{
    /// <summary>Gets or sets the brush that colors the icon.</summary>
    Brush Foreground { get; set; }

    /// <summary>Creates a new element that draws the icon.</summary>
    /// <returns>The element.</returns>
    IIconElement CreateIconElement();
}
