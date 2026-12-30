// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>An icon drawn with a character of a font.</summary>
public interface IFontIcon : IIconElement
{
    /// <summary>Gets or sets the font the character comes from.</summary>
    FontFamily FontFamily { get; set; }

    /// <summary>Gets or sets the size of the character.</summary>
    double FontSize { get; set; }

    /// <summary>Gets or sets the style of the character.</summary>
    FontStyle FontStyle { get; set; }

    /// <summary>Gets or sets the weight of the character.</summary>
    FontWeight FontWeight { get; set; }

    /// <summary>Gets or sets the character.</summary>
    string? Glyph { get; set; }
}
