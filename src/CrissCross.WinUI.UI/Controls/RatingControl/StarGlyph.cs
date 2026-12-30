// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The symbol of one star of a rating.</summary>
/// <param name="Symbol">The symbol.</param>
/// <param name="IsFilled">Whether the symbol is filled.</param>
internal readonly record struct StarGlyph(SymbolRegular Symbol, bool IsFilled);
