// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>An element that draws an icon. Icon properties accept any of these.</summary>
[TypeConverter(typeof(IconElementConverter))]
public interface IIconElement
{
    /// <summary>Gets or sets the brush that colors the icon.</summary>
    Brush Foreground { get; set; }
}
