// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>What <see cref="FontIcons"/> needs from a font icon.</summary>
internal interface IFontIconHost : IFontIcon
{
    /// <summary>Gets the block that draws the character, once it exists.</summary>
    TextBlock? Glyphs { get; }
}
